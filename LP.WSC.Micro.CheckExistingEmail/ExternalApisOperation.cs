using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.ExternalApis;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.UI;

namespace LP.WSC.Micro.ExternalApis
{
    public class ExternalApisOperation
    {
        ExternalApis ExternalApisObj = new ExternalApis();
        private static bool SkipRefundProcess = Convert.ToBoolean(ConfigurationManager.AppSettings["SkipRefundProcess"]);
        private static bool IsKuwait = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKuwait"]);
        private int MNPNumberOfRetries = Convert.ToInt16(ConfigurationManager.AppSettings.Get("MNPNumberOfRetries"));
        private static string expiryDuration = System.Configuration.ConfigurationManager.AppSettings["ExpiryRedeemedDuration"];
        private static string channles = System.Configuration.ConfigurationManager.AppSettings["Channles"];
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();

        private static string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        public booleanResult CheckExistingEmail(string email)
        {
            booleanResult Response = new booleanResult();
            ExternalApis CheckExistingEmailObj = new ExternalApis();
            bool result = CheckExistingEmailObj.CheckEmail(email);
            if (result)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public DetailsResponse GetDetails(string Param, int ID)
        {
            DetailsResponse Response = new DetailsResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            Response = ExternalApisObj.GetDetails(Param, ID);
            if (Response.Response.IsSuccess == true)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public FlowStatusesResponse FlowStatuses(string email)
        {
            FlowStatusesResponse Response = new FlowStatusesResponse();
            string Email = string.Empty;
            ExternalApis ExternalApisObj = new ExternalApis();

            Response = ExternalApisObj.FlowStatuses(email);

            return Response;
        }

        public SavedPlanResponse GetSavesdPlan(string MSISDN)
        {
            SavedPlanResponse Response = new SavedPlanResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetSavesdPlan(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public BookedNumberResponse GetUserBookedNumbers(string Email)
        {
            BookedNumberResponse Response = new BookedNumberResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int result = -1;
            Response.ListResult = ExternalApisObj.GetUserBookedNumbers(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public BookedNumberResponseV2 GetUserBookedNumbersV2(string Email)
        {
            BookedNumberResponseV2 Response = new BookedNumberResponseV2();
            ExternalApis ExternalApisObj = new ExternalApis();
            int result = -1;
            Response.ListResult = ExternalApisObj.GetUserBookedNumbersV2(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public UpdateEmailRequestResponse UpdateEmailRequest(string NewEmail, string OldEmail)
        {
            UpdateEmailRequestResponse Response = new UpdateEmailRequestResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = ExternalApisObj.UpdateEmailRequest(NewEmail, OldEmail);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public GetSavedRequestMNPResponse GetSavedRequestMNP(string Email)
        {
            GetSavedRequestMNPResponse Response = new GetSavedRequestMNPResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetSavedRequestMNP(Email, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.youDontHaveAnyNumberReservedToMNP].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.theEmailDoesNotHaveInitialMNP].Result;
            }
            else if (responseCode == -5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.SignatureIdNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public CustomerDetailsResponse GetCustomerDetails(string Email)
        {
            {
                CustomerDetailsResponse Response = new CustomerDetailsResponse();
                ExternalApis ExternalApisObj = new ExternalApis();
                int responseCode = -1;
                Response = ExternalApisObj.GetCustomerDetails(Email, out responseCode);

                if (responseCode == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responseCode == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return Response;
            }
        }

        public CheckOperation checkRequestedOperation(string email)
        {
            CheckOperation Response = new CheckOperation();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = 0;
            Response = ExternalApisObj.checkRequestedOperation(email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public RandomNumberResponse GetRandomNumber(string email)
        {
            RandomNumberResponse Response = new RandomNumberResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = 0;
            Response = ExternalApisObj.GetRandomNumber(email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public RegisterResponse Register(string email, string productCode)
        {
            RegisterResponse booleanResultobj = new RegisterResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.Register(email, "", "", productCode, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult Terminatenumber(string MSISDN)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            ExternalApisObj.Terminatenumber(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult Redeemnumber(string MSISDN, string token, string deviceIdentifier)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            ExternalApisObj.Redeemnumber(MSISDN, token, deviceIdentifier, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        {

            int.Parse($"2727{"-1"}");


            GetEmailByMsisdinResponse booleanResultobj = new GetEmailByMsisdinResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj.email = ExternalApisObj.GetEmailByMsisdin(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult VerifiEmailAddress(string email)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            booleanResultobj.Response.IsSuccess = ExternalApisObj.VerifiEmailAddress(email);
            if (booleanResultobj.Response.IsSuccess == true)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public NotifiDLGeneratorResponse NotificationDeepLinkingGenerator(NotifiDLGeneratorRequest request)
        {
            NotifiDLGeneratorResponse booleanResultobj = new NotifiDLGeneratorResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = 0;
            booleanResultobj = ExternalApisObj.NotificationDeepLinkingGenerator(request, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult UpdateSavedMNP(string email, int status)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            bool result = ExternalApisObj.UpdateSavedMNP(email, status);
            if (result)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public GetActiveCreditCardIDsByMSISDNsResponse GetActiveCreditCardIDsByMSISDNs(List<string> MSISDNs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetActiveCreditCardIDsByMSISDNsResponse response = new GetActiveCreditCardIDsByMSISDNsResponse();
            response.CreditCardIDs = ExternalApisObj.GetActiveCreditCardIDsByMSISDNs(MSISDNs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public GetActiveCreditCardIDsByMSISDNsResponse GetCreditCardIDsByMSISDNs(List<string> MSISDNs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetActiveCreditCardIDsByMSISDNsResponse response = new GetActiveCreditCardIDsByMSISDNsResponse();
            response.CreditCardIDs = ExternalApisObj.GetCreditCardIDsByMSISDNs(MSISDNs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        /// <summary>
        /// Getting a credit cards ids by emails
        /// </summary>
        /// <param name="emails">Emails for searching</param>
        /// <returns></returns>
        public GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails)
        {
            var externalApis = new ExternalApis();
            var creditCardIDsWithEmails = externalApis.GetCreditCardIDsByEmails(emails);
            var response = new GetCreditCardIDsByEmailsResponse()
            {
                CreditCardIDs = creditCardIDsWithEmails,
                Response = new ValidationMsg()[ResponseCode.Success].Result
            };
            return response;
        }

        public DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorById(int operationId, string email)
        {
            DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorByIdResponseobj = new DeepLinkingGeneratorByIdResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            DeepLinkingGeneratorByIdResponseobj.URL = ExternalApisObj.DeepLinkingGeneratorById(operationId, email, out responseCode);
            if (responseCode == 0)
            {
                DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return DeepLinkingGeneratorByIdResponseobj;
        }

        public GetMSISDNsByCreditCardIDsResponse GetMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetMSISDNsByCreditCardIDsResponse response = new GetMSISDNsByCreditCardIDsResponse();
            response.CreditCardIDs = ExternalApisObj.GetMSISDNsByCreditCardIDs(CreditCardIDs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;
        }

        public booleanResult SIMActivated(string MSISDN, string IMSI, string dealerCode)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int code = -1;
            bool result = ExternalApisObj.SIMActivated(MSISDN, IMSI, dealerCode, out code);
            if (code == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (code == -2)
            {

                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.DealerCodeOutOfRange].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;

        }


        public booleanResult CancelCommitedNumber(string MSISDN)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;

            ExternalApisObj.CancelCommitedNumber(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public GetDeiveryInfoResponse GetDeiveryInfomation(string email)
        {
            GetDeiveryInfoResponse getDeiveryInfoResponseobj = new GetDeiveryInfoResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            getDeiveryInfoResponseobj = ExternalApisObj.GetDeiveryInfomation(email, out responseCode);
            if (responseCode == 0)
            {
                getDeiveryInfoResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                getDeiveryInfoResponseobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            return getDeiveryInfoResponseobj;
        }

        public booleanResult ExtendInitialNumberToChange(string email)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;

            ExternalApisObj.ExtendInitialNumberToChange(email, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoReserveNumberToChange].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        public booleanResult TerminationAccount(string email, string terminationReason = "")
        {
            booleanResult Response = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            bool result = ExternalApisObj.TerminationAccount(email, out responseCode, terminationReason);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ActiveNumberWasNotTerminated].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
        public GetOngoingDeliveryResponse GetOngoingDeliveryData()
        {
            GetOngoingDeliveryResponse GetOngoingDeliveryResponseobj = new GetOngoingDeliveryResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            GetOngoingDeliveryResponseobj = ExternalApisObj.GetOngoingDeliveryData();
            GetOngoingDeliveryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return GetOngoingDeliveryResponseobj;
        }

        public RegisterResponse Register(string email, string contactNumber, string productCode)
        {
            RegisterResponse booleanResultobj = new RegisterResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj.CustomerId = ExternalApisObj.RegisterWithContact(email, "", "", contactNumber, productCode, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            responseCode = ExternalApisObj.CancelScheduledActions(email, ScheduledAction);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        //public booleanResult UpdateCustomerIdStatus(UpdateIDRequest updateIDRequest)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    ExternalApis ExternalApisObj = new ExternalApis();
        //    int responseCode = -1;
        //    bool result = ExternalApisObj.UpdateCustomerIdStatus(updateIDRequest, out responseCode);
        //    if (responseCode == 0 && result)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == 1)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.documentDoesNotExist].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}


        public booleanResult AddHomeScreenNotification(int notificationId, string email, DateTime startDate, DateTime? endDate)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            if (ExternalApisObj.AddHomeScreenNotification(notificationId, email, startDate, endDate))
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }



        public PaymentHistoryLogs GetPaymentTransactionsHistory(string email, DateTime fromDate, DateTime toDate)
        {
            PaymentHistoryLogs getPaymentTransactionsHistoryeobj = new PaymentHistoryLogs();
            ResponseCode responseCode = new ResponseCode();
            getPaymentTransactionsHistoryeobj = ExternalApisObj.GetPaymentTransactionsHistory(email, fromDate, toDate, out responseCode);
            getPaymentTransactionsHistoryeobj.Response = (new ValidationMsg())[responseCode].Result;
            return getPaymentTransactionsHistoryeobj;
        }



        public CustomerAge GetCustomerAge(string email)
        {
            CustomerAge customerageobj = new CustomerAge();
            int age = 0;
            ResponseCode responseCode = new ResponseCode();
            ExternalApisObj.GetCustomerAge(email, out age, out responseCode);
            customerageobj.Age = age;
            customerageobj.Response = (new ValidationMsg())[responseCode].Result;
            return customerageobj;

        }


        public GetMSISDNsByCreditCardIDsResponse GetActiveMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetMSISDNsByCreditCardIDsResponse response = new GetMSISDNsByCreditCardIDsResponse();
            response.CreditCardIDs = ExternalApisObj.GetActiveMSISDNsByCreditCardIDs(CreditCardIDs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }


        public booleanResult UpdateServiceStatus(ServiceStatusObj serviceStatusObj)
        {
            booleanResult response = new booleanResult();
            ResponseCode responseCode;
            ExternalApisObj.UpdateServiceStatus(serviceStatusObj.transactionID, serviceStatusObj.status, out responseCode);
            response.Response = (new ValidationMsg())[responseCode].Result;
            return response;
        }

        public CustomerPromoCodesResponse GetCustomerPromoCodes(string email)
        {
            CustomerPromoCodesResponse customerPromoCodesObj = new CustomerPromoCodesResponse();
            ResponseCode responseCode = new ResponseCode();
            customerPromoCodesObj = ExternalApisObj.GetCustomerPromoCodes(email, out responseCode);
            customerPromoCodesObj.Response = (new ValidationMsg())[responseCode].Result;
            return customerPromoCodesObj;
        }

        public CustomerScheduledActionResponse GetCustomerScheduledActions(string email)
        {
            CustomerScheduledActionResponse customerScheduledActionObj = new CustomerScheduledActionResponse();
            ResponseCode responseCode = new ResponseCode();
            customerScheduledActionObj = ExternalApisObj.GetCustomerScheduledActions(email, out responseCode);
            customerScheduledActionObj.Response = (new ValidationMsg())[responseCode].Result;
            return customerScheduledActionObj;
        }

        public booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate)
        {
            booleanResult booleanResultObj = new booleanResult();
            ResponseCode responseCode = new ResponseCode();
            ExternalApisObj.ModifyCustomerScheduledAction(email, action, scheduledAction, autoResumePlanDate, out responseCode);
            booleanResultObj.Response = (new ValidationMsg())[responseCode].Result;


            return booleanResultObj;
        }

        /// <summary>
        /// Get registration info
        /// If registration is not exist - register
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Registered customer info</returns>
        public GetRegistrationInfoResponse GetRegistrationInfo(string email)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            var response = externalApi.GetRegistrationInfo(email, out responseCode);
            response.Response = (new ValidationMsg())[responseCode].Result;
            return response;
        }

        /// <summary>
        /// Get number info
        /// </summary>
        /// <param name="msisdn">Phone number</param>
        /// <returns>Phone number info</returns>
        public GetNumberInfoResponse GetNumberInfo(string msisdn)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            var response = externalApi.GetNumberInfo(msisdn, out responseCode);
            response.Response = (new ValidationMsg())[responseCode].Result;
            return response;
        }

        /// <summary>
        /// Reserve special number for customer
        /// </summary>
        /// <param name="email">Email</param>
        /// <param name="msisdn">Phone number</param>
        /// <param name="vanityLevel">Vanity level</param>
        /// <returns>Reservation response</returns>
        public ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            externalApi.ReserveNumber(email, msisdn, vanityLevel, out responseCode);
            var response = new ReserveNumberResponse
            {
                Response = (new ValidationMsg())[responseCode].Result
            };
            return response;
        }

        /// <summary>
        /// check is the Account Recovery in mode
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>booleanResult response</returns>
        public booleanResult IsAccountRecovery(string email)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            externalApi.IsAccountRecovery(email, out responseCode);
            booleanResult response = new booleanResult
            {
                Response = (new ValidationMsg())[responseCode].Result
            };
            return response;
        }


        /// <summary>
        /// to retrieve the customer platform (Android, iOS)
        /// </summary>
        /// <param name="email">email address</param>
        /// <returns></returns>
        public GetCustomerChannelResponse GetCustomerChannel(string email)
        {
            var externalApi = new ExternalApis();
            GetCustomerChannelResponse response = new GetCustomerChannelResponse();
            response.ChannelId = externalApi.GetCustomerChannel(email);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public booleanResult SendVerificationCode(string email)
        {
            var externalApi = new ExternalApis();
            booleanResult response = new booleanResult();
            response = externalApi.SendVerificationCode(email);
            return response;
        }

        public SendVerificationCodeForVVIPCustomerResponse SendVerificationCodeForVVIPCustomer(string email)
        {
            var externalApi = new ExternalApis();
            SendVerificationCodeForVVIPCustomerResponse response = new SendVerificationCodeForVVIPCustomerResponse();
            response = externalApi.SendVerificationCodeForVVIPCustomer(email);
            return response;
        }


        public booleanResult VVIPSignUp(string msisdn, string email)
        {
            var externalApi = new ExternalApis();
            booleanResult response = new booleanResult();
            response = externalApi.VVIPSignUp(msisdn, email);
            return response;
        }



        public booleanResult UpdateProduct(string productCode, string email)
        {
            var externalApi = new ExternalApis();
            booleanResult response = new booleanResult();
            response = externalApi.UpdateProduct(productCode, email);
            return response;
        }


        public TerminationAccounts TerminationAccounts(List<DataContact.ExternalApis.AccountDetails> accounts)
        {
            var externalApi = new ExternalApis();
            TerminationAccounts response = new TerminationAccounts();
            response.TerminationResult = externalApi.TerminationAccounts(accounts);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public booleanResult CancelReservation(string MSISDN)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            externalApi.CancelReservation(MSISDN);
            booleanResult response = new booleanResult
            {
                Response = (new ValidationMsg())[responseCode].Result
            };
            return response;
        }

        public booleanResult HandleSRETrigger(string MSISDN, string trigertype, string triggerKey)
        {
            List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
            List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();

            string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
            string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
            string NotificationBrand = NotificationBrandVirgin;

            booleanResult Result = new booleanResult();
            if (trigertype == TriggerType.BeforeRenew.ToString())
            {

                int regId = 0;

                using (WSCEntities db = new WSCEntities())
                {
                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {
                        if (!string.IsNullOrEmpty(MSISDN))
                        {

                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                            try
                            {
                                string Brand;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out Brand);
                                LP.WSC.Core.Logs.Logs.IntegrationError("GetNobillAccountNumber", " NobillAccountNo: " + NobillAccountNo + " MSISDN: " + MSISDN + " Brand: " + Brand);
                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == Brand))
                                    {
                                        NotificationBrand = NotificationBrandFriendi;
                                    }
                                    else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == Brand))
                                    {
                                        NotificationBrand = NotificationBrandVirgin;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("GetNobillAccountNumber", ex.Message);
                                throw;
                            }
                        }

                        regId = (int)bookedNumber.RegId;
                        var threshold = db.Threshold.FirstOrDefault(p => p.RegId == regId);

                        if (threshold != null && threshold.IsActive == 1)
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"BeforeRenew.{triggerKey}day.AutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


                            //return Result;
                        }

                        else
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"BeforeRenew.{triggerKey}day.WithoutAutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


                        }

                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", MSISDN);
                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("Virgin-Brand", NotificationBrand);
                        return Result;
                    }
                }
            }
            else if (trigertype == TriggerType.Renew.ToString())
            {

                int regId = 0;

                using (WSCEntities db = new WSCEntities())
                {

                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {

                        if (!string.IsNullOrEmpty(MSISDN))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                            try
                            {
                                string Brand;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out Brand);
                                LP.WSC.Core.Logs.Logs.IntegrationError("GetNobillAccountNumber", " NobillAccountNo: " + NobillAccountNo + " MSISDN: " + MSISDN + " Brand: " + Brand);
                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == Brand))
                                    {
                                        NotificationBrand = NotificationBrandFriendi;
                                    }
                                    else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == Brand))
                                    {
                                        NotificationBrand = NotificationBrandVirgin;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("GetNobillAccountNumber", ex.Message);
                                throw;
                            }
                        }

                        regId = (int)bookedNumber.RegId;
                        var threshold = db.Threshold.FirstOrDefault(p => p.RegId == regId);

                        if (threshold != null && threshold.IsActive == 1)
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "Renew-withAutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            //return Result;
                        }

                        else
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "Renew-WithoutAutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        }
                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", bookedNumber.BookedNumber);
                        return Result;
                    }

                }
            }
            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "0");
            Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Result;


        }

        public void OnbordingRefund(string email)
        {
            LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
            Core.CASService.BusinessBaseResponse NumberChangeResult = null;
            if (!SkipRefundProcess)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);


                    if (registration != null)
                    {
                        int regId = registration.ID;

                        var bookednumbers = db.Booked_Numbers.Where(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                        if (bookednumbers.All(x => x.RegId == regId && x.BookingStatus == 1))
                        {
                            throw new Exception("NUmber is Active or in use");
                        }
                        var inActivenumbers = bookednumbers.Where(x => x.BookingStatus == 0);

                        foreach (var bookednumber in inActivenumbers)
                        {
                            if (bookednumber.ReservationStatus == (int)ReservationType.commit)

                                CancelCommitedNumber(bookednumber.BookedNumber);
                            else
                                CancelReservation(bookednumber.BookedNumber);

                            //CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                        }

                        if (!bookednumbers.Any(x => x.BookingStatus == 1))
                        {
                            UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);

                            if (usercreditcard != null)
                                usercreditcard.IsActive = false;

                            CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);

                            registration.IsActive = false;
                            registration.TerminationDate = DateTime.Now;
                            registration.AccountStatus = (int)AccountStatus.Terminated;
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        throw new Exception("Email is not valid");
                    }


                }
            }
        }

        public FatherAccountId GetFatherAccountId(string Email)
        {
            FatherAccountId Response = new FatherAccountId();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetFatherAccountId(Email, out responseCode);

            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult ValidateAndRegisterFamily(ValidateAndRegisterFMRequest request)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.ValidateAndRegisterFamily(request, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
            }
            else if (responseCode == -7)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FMEmailExist].Result;
            }
            else if (responseCode == -8)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoFreeNumberToReserve].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult CancelDealerRegistertion(string MSISDN)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.CancelDealerRegistertion(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
            }
            else if (responseCode == -7)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FMEmailExist].Result;
            }
            else if (responseCode == -8)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoFreeNumberToReserve].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        public booleanResult ChangeEmail(string OldEmail, string NewEmail)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.ChangeEmail(OldEmail, NewEmail, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.ThisEmailIsAlreadyInUse].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }

            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }

            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public CreditCardDetailsResponse GetCreditCardDetails(string CRMAccountNumber)
        {
            CreditCardDetailsResponse booleanResultobj = new CreditCardDetailsResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.GetCreditCardDetails(CRMAccountNumber, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidCreditCard].Result;
            }

            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
            }

            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        public void MNPStatus(string MSISDN, int statusId, int code, string message, string IMSI, bool IsEsim)
        {
            booleanResult Results = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers UpdateBookedNumberStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP == true);
                if (UpdateBookedNumberStatus != null)
                {
                    UpdateBookedNumberStatus.MNPStatusID = statusId;
                    UpdateBookedNumberStatus.MNPStatusUpdateTime = DateTime.Now;
                    if (IsKuwait)
                    {
                        UpdateBookedNumberStatus.MNP_Details.MNPErrorCode = code;
                        UpdateBookedNumberStatus.MNP_Details.MNPErrorMessage = message;
                    }
                    bool ProccessRefund = false;
                    bool captureAmount = false;
                    switch (statusId)
                    {
                        case 2:
                            HttpClientContext.Add("ResponseCode", "Rejected");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
                            UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
                            UpdateBookedNumberStatus.BookingStatus = 0;
                            ProccessRefund = true;
                            break;
                        case 3:
                            HttpClientContext.Add("ResponseCode", "Activated");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            UpdateBookedNumberStatus.BookingStatus = 1;
                            UpdateBookedNumberStatus.ReservationStatus = 3;
                            captureAmount = true;
                            break;
                        case 4:
                            HttpClientContext.Add("ResponseCode", "Cancelled");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
                            UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
                            UpdateBookedNumberStatus.BookingStatus = 0;
                            ProccessRefund = true;
                            break;
                        case 5:
                            HttpClientContext.Add("ResponseCode", "Accepted");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            UpdateBookedNumberStatus.BookingStatus = 1;
                            UpdateBookedNumberStatus.ReservationStatus = 3;
                            captureAmount = true;
                            break;
                        case 7:
                            HttpClientContext.Add("ResponseCode", "SendSMS");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            if (IsKuwait)
                            {
                                UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter = 0;
                            }
                            break;
                        case 8:
                            HttpClientContext.Add("ResponseCode", "SMSReceived");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            if (IsKuwait)
                            {
                                UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter = 0;
                            }
                            break;
                        case 9:
                            HttpClientContext.Add("ResponseCode", "SMSNotReceived");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);

                            if (IsKuwait)
                            {


                                if (UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter < MNPNumberOfRetries)
                                {
                                    UpdateBookedNumberStatus.MNPStatusID = (int)eMNPStatus.SMSNotReceived;

                                    UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter += 1;

                                    UpdateBookedNumberStatus.ActivationState = null;
                                }
                                else
                                {
                                    UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
                                    UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
                                    UpdateBookedNumberStatus.BookingStatus = 0;


                                    UpdateBookedNumberStatus.MNPStatusID = (int)eMNPStatus.Rejected;
                                    UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter += 1;

                                }
                            }
                            else
                            {
                                UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
                                UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
                                UpdateBookedNumberStatus.BookingStatus = 0;
                                ProccessRefund = true;
                                UpdateBookedNumberStatus.MNPStatusID = (int)eMNPStatus.Rejected;
                            }
                            break;
                        case 10:
                            HttpClientContext.Add("ResponseCode", "ActivationFailed");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);

                            break;
                        case 11:
                            HttpClientContext.Add("ResponseCode", "MNPDonePendingActivation");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            break;
                        case 12:
                            HttpClientContext.Add("ResponseCode", "ActivationReceived");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            UpdateBookedNumberStatus.ActivationState = 1;
                            if (!string.IsNullOrEmpty(IMSI) || IsEsim)
                            {
                                var ESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == UpdateBookedNumberStatus.RegId && x.BookedNumberID == UpdateBookedNumberStatus.ID);
                                if (ESimDetails == null)
                                {
                                    if (string.IsNullOrWhiteSpace(IMSI))
                                    {
                                        IMSI = null;
                                    }
                                    ESimDetails NewSIM = new ESimDetails()
                                    {
                                        IMSI = IMSI,
                                        IsESIM = IsEsim,
                                        BookedNumberID = UpdateBookedNumberStatus.ID,
                                        RegID = UpdateBookedNumberStatus.RegId ?? 0,
                                        IsValid = true
                                    };
                                    db.ESimDetails.Add(NewSIM);
                                }
                                else
                                {
                                    if (string.IsNullOrWhiteSpace(IMSI))
                                    {
                                        IMSI = null;
                                    }
                                    ESimDetails.IMSI = IMSI;
                                    ESimDetails.IsESIM = IsEsim;
                                    ESimDetails.IsValid = true;
                                }
                                db.SaveChanges();
                            }

                            //------------------------
                            break;
                        case 13:
                            HttpClientContext.Add("ResponseCode", "MNPSubmissionFailed");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            ProccessRefund = true;
                            if (IsKuwait)
                            {
                                if (UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter < MNPNumberOfRetries)
                                {
                                    UpdateBookedNumberStatus.MNPStatusID = (int)eMNPStatus.MNPSubmissionFailed;
                                    UpdateBookedNumberStatus.ActivationState = null;
                                    //UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter += 1;
                                }
                                else
                                {
                                    UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
                                    UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
                                    UpdateBookedNumberStatus.BookingStatus = 0;
                                    UpdateBookedNumberStatus.MNPStatusID = (int)eMNPStatus.Rejected;
                                    //UpdateBookedNumberStatus.MNP_Details.MNPRetryCounter += 1;
                                }
                            }
                            else
                            {
                                UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
                                UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
                                UpdateBookedNumberStatus.BookingStatus = 0;
                                UpdateBookedNumberStatus.MNPStatusID = (int)eMNPStatus.Rejected;
                            }

                            break;
                        default:
                            HttpClientContext.Add("ResponseCode", "Pending");
                            HttpClientContext.Add("uniqueDeviceId", MSISDN);
                            break;
                    }
                    db.SaveChanges();
                    try
                    {
                        if (captureAmount)
                        {
                            string data = null;
                            string voice_LCL = null;
                            string voice_INT = null;
                            string data_SOCIAL = null;
                            string voice_FLIXE = null;
                            string Premium_MSISDN = null;
                            string price = "0";
                            string Language = HttpClientContext.Get("Lang");
                            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                            List<Service> AvailableService = null;

                            var AuthPayment = db.ServicePayment.Where(x => x.RegId == UpdateBookedNumberStatus.RegId && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                            if (AuthPayment == null)
                            {
                                var childNumber = db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == UpdateBookedNumberStatus.RegId);
                                if (childNumber != null)
                                {
                                    AuthPayment = db.ServicePayment.Where(x => x.RegId == childNumber.MainRegId && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                                }
                            }

                            if (AuthPayment != null)
                            {
                                string subscriptionType = String.Empty;

                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(UpdateBookedNumberStatus.BookedNumber, out subscriptionType);
                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    {
                                        subscriptionType = NotificationBrandFriendi;
                                    }
                                    else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    {
                                        subscriptionType = NotificationBrandVirgin;
                                    }

                                }
                                var isforFamily = false;
                                if (AuthPayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || AuthPayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)
                                {
                                    isforFamily = true;
                                }
                                UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                UpdateAuthorizeRequest.AuthID = AuthPayment.PAYID;
                                UpdateAuthorizeRequest.Subscribername = null;
                                UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                UpdateAuthorizeRequest.Channel = null;
                                UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + UpdateBookedNumberStatus.BookedNumber + "_Charge";
                                if (isforFamily)
                                    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString() + Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + "_" + UpdateBookedNumberStatus.BookedNumber + "_Charge";

                                UpdateAuthorizeRequest.Ownertelno = null;
                                UpdateAuthorizeRequest.Ownertown = null;
                                UpdateAuthorizeRequest.Device = null;
                                UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                UpdateAuthorizeRequest.IsSuccess = true;
                                var parameterList = new List<Core.Utilites.EventParam>();

                                parameterList.Add(new Core.Utilites.EventParam() { Name = "MSISDN", Value = UpdateBookedNumberStatus.BookedNumber });
                                parameterList.Add(new Core.Utilites.EventParam() { Name = "TotalAmount", Value = AuthPayment.Amount.ToString() });
                                if (postpaidproducts.Contains(UpdateBookedNumberStatus.ProductCode))
                                {
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "Product", Value = "Postpaid" });
                                }
                                else
                                {
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "Product", Value = "Prepaid" });
                                }


                                var notificationAPIName = "Redeemnumber/OnboardingPaymentCapture";
                                UpdateAuthorizeResponse = paymentGateWayAPIs.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                if (UpdateAuthorizeResponse.response.IsSuccess)
                                {
                                    var strData = JsonConvert.DeserializeObject<dynamic>(UpdateAuthorizeResponse.response.SuccessMessage);
                                    var servicePayment = new ServicePayment
                                    {
                                        PaymentTransactionId = strData.PaymentTransactionsId,
                                        ServiceId = isforFamily ? (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment : (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding,
                                        MSISDN = AuthPayment.MSISDN,
                                        CreationDate = DateTime.Now,
                                        RegId = AuthPayment.RegId,
                                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                                        Amount = AuthPayment.Amount,
                                        PAYID = AuthPayment.PAYID,
                                        OrderID = strData.OrderId,
                                        IsConfirmed = true,
                                        IsServiceDelivered = true,
                                        PaymentStatus = (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed,
                                    };
                                    db.ServicePayment.Add(servicePayment);
                                    db.SaveChanges();
                                    UpdateBookedNumberStatus.ServicePaymentId = servicePayment.ID;
                                    db.SaveChanges();

                                    var userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == UpdateBookedNumberStatus.ID);

                                    if (userSelectedPlan != null && !string.IsNullOrEmpty(userSelectedPlan.SubscriptionTypeIDs))
                                    {
                                        List<int> intPlanID = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();

                                        using (PlanServiceClient client = new PlanServiceClient())
                                        {
                                            AvailableService = client.GetServices(new ServiceRequest { ServiceIds = intPlanID, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle }, IncludeDisabledServices = true });
                                        }

                                        if (AvailableService != null && AvailableService.Count > 0)
                                        {
                                            foreach (var subscription in AvailableService)
                                            {

                                                if (subscription.ServiceType.ToString() == "DATA")
                                                {
                                                    data = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "VOICE_INT")
                                                {
                                                    voice_INT = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "VOICE_LCL")
                                                {
                                                    voice_LCL = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "DATA_SOCIAL")
                                                {
                                                    data_SOCIAL = subscription.NotificationName;
                                                }
                                                else if (subscription.ServiceType.ToString() == "VOICE_FLEXI")
                                                {
                                                    voice_FLIXE = subscription.NotificationName;
                                                }

                                            }
                                        }
                                        if (string.IsNullOrEmpty(data_SOCIAL))
                                        {
                                            try
                                            {
                                                SubscribeRequest req = new SubscribeRequest();
                                                req.ServiceIds = intPlanID;
                                                req.CustomerInfo = new SRECustomerInfo
                                                {
                                                    ProductCode = int.Parse(UpdateBookedNumberStatus.ProductCode),
                                                    MSISDN = UpdateBookedNumberStatus?.BookedNumber
                                                };
                                                if (userSelectedPlan.PromotionId != null)
                                                    req.Promotion = new PromotionRequest()
                                                    {
                                                        PromotionId = (int)userSelectedPlan.PromotionId
                                                    };
                                                using (POPlanServices client = new POPlanServices())
                                                {
                                                    var PackagePrice = client.GetPackagePrice(req, true, out var priceResultCode);
                                                    if (PackagePrice != null && PackagePrice.Promotions != null && PackagePrice.Promotions.Count > 0)
                                                    {
                                                        var dataSocial = PackagePrice.Promotions.FirstOrDefault(p => p.FreePlan != null && !p.FreePlan.IsOptional && p.PromotionDTO.Value.Replace("_", "-").Contains("DATA-SOCIAL"));
                                                        if (dataSocial != null)
                                                        {
                                                            var name = dataSocial.PluginCode.Split('_');
                                                            data_SOCIAL = name.Length > 1 ? name[1] : name[0];
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                            }
                                        }


                                    }


                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "RT7_Data", Value = data });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "RT7_International_Min", Value = voice_INT });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "RT7_Local_Min", Value = voice_LCL });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "DevicePrice", Value = null });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "VOICE_FLEXI", Value = voice_FLIXE });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "TagName", Value = UpdateBookedNumberStatus.TagName });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "Premium_MSISDN_Price", Value = price });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "NE_UserIdentifier_Email", Value = UpdateBookedNumberStatus.Email });
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "lang", Value = Language });

                                    HttpClientContext.Add("BookedNumber", UpdateBookedNumberStatus.BookedNumber);
                                    HttpClientContext.Add("plans", parameterList);
                                    HttpClientContext.Add("ResponseCode", "8");
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "PaymentCapture", Value = "Success" });
                                    //service payment
                                }

                                else
                                {
                                    notificationAPIName = "Redeemnumber/FailedOnboardingPaymentCapture";
                                    parameterList.Add(new Core.Utilites.EventParam() { Name = "PaymentCapture", Value = "Failure" });
                                    var status = (int)Core.wsPaymentGateWay.PaymentStatus.PaymentError;

                                    var servicePayment = new ServicePayment
                                    {
                                        PaymentTransactionId = AuthPayment.PaymentTransactionId,
                                        ServiceId = isforFamily ? (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment : (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding,
                                        MSISDN = AuthPayment.MSISDN,
                                        CreationDate = DateTime.Now,
                                        RegId = AuthPayment.RegId,
                                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                                        Amount = AuthPayment.Amount,
                                        PAYID = AuthPayment.PAYID,
                                        OrderID = AuthPayment.OrderID,
                                        PaymentStatus = status
                                    };
                                    db.ServicePayment.Add(servicePayment);
                                    db.SaveChanges();
                                    NobillCustomerDetails.ModifySubscription(UpdateBookedNumberStatus.BookedNumber, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockchargeactivity);
                                    //-------------------------------chargeAuthorizedAmount
                                }
                                NotificationEngine notification = new NotificationEngine();
                                notification.CallNotification(notificationAPIName, UpdateBookedNumberStatus.Registration.Email, new PostEventData() { EventParam = parameterList }, "8", subscriptionType).GetAwaiter().GetResult();

                            }


                        }
                        if (ProccessRefund)
                        {
                            var AuthPayment = db.ServicePayment.Where(x => x.RegId == UpdateBookedNumberStatus.RegId && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                            if (AuthPayment == null)
                            {
                                var childNumber = db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == UpdateBookedNumberStatus.RegId);
                                if (childNumber != null)
                                {
                                    AuthPayment = db.ServicePayment.Where(x => x.RegId == childNumber.MainRegId && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                                }
                            }
                            if (AuthPayment != null)
                            {
                                PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                                UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                UpdateAuthorizeRequest.AuthID = AuthPayment.PAYID;
                                UpdateAuthorizeRequest.Subscribername = null;
                                UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                UpdateAuthorizeRequest.Channel = null;
                                UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_Void";
                                UpdateAuthorizeRequest.Ownertelno = null;
                                UpdateAuthorizeRequest.Ownertown = null;
                                UpdateAuthorizeRequest.Device = null;
                                UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                UpdateAuthorizeRequest.IsSuccess = false;
                                UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                if (UpdateAuthorizeResponse.response.IsSuccess)
                                {
                                    AuthPayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                                    db.SaveChanges();
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                    }

                    
                   
                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }
                else
                {

                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                }

            }


        }

        public booleanResult CancelInitialReservation(string MSISDN, string Email)
        {
            booleanResult response = new booleanResult();
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            response = externalApi.CancelInitialReservation(MSISDN, Email);

            return response;
        }

        public booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        {
            booleanResult response = new booleanResult();
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            response = externalApi.ExtendNumberReservation(MSISDN, Email, ExtensionPeriodinDays);


            return response;
        }

        public BookedNumberResponseV2 GetAllUserBookedNumbers(string Email)
        {
            BookedNumberResponseV2 Response = new BookedNumberResponseV2();
            ExternalApis ExternalApisObj = new ExternalApis();
            int result = -1;
            Response.ListResult = ExternalApisObj.GetAllUserBookedNumbers(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        //public BookedNumberResponseV2 GetAllUserBookedNumbersV2(string Email)
        //{
        //    BookedNumberResponseV2 Response = new BookedNumberResponseV2();
        //    ExternalApis ExternalApisObj = new ExternalApis();
        //    int result = -1;
        //    Response.ListResult = ExternalApisObj.GetAllUserBookedNumbersV2(Email, out result);
        //    if (result == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        public booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays)
        {
            booleanResult response = new booleanResult();
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            response = externalApi.ReBookExpiredNumber(expiredNumber, email, extensionPeriodinDays);

            return response;
        }

        public PaymentbooleanResult PaymentTool(string PaymentId)
        {
            int count = 0;
            PaymentbooleanResult response = new PaymentbooleanResult();
            // var responseCode = new ResponseCode();
            List<string> notpayed = new List<string>();
            List<String> payids = PaymentId.ToStringList();
            WSCEntities context = new WSCEntities();
            List<ServicePayment> payments = context.ServicePayment.Where(x => payids.Contains(x.PAYID)).ToList();
            foreach (string payid in payids)
            {
                var payment1 = payments.FirstOrDefault(x => x.PAYID == payid);
                if (payment1 != null)
                {
                    count += 1;
                    payment1.IsConfirmed = true;
                    payment1.IsServiceDelivered = true;
                    payment1.PaymentStatus = 4;
                }
                else
                {
                    notpayed.Add(payid);
                }

            }
            context.SaveChanges();
            response.Count = count;
            response.Payids = notpayed;
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public AddpaymentResult AddPaymentTool(string PaymentTransactionid)
        {
            int count = 0;
            AddpaymentResult response = new AddpaymentResult();
            // var responseCode = new ResponseCode();
            List<string> notpayed = new List<string>();
            List<int> payids = new List<int>();
            payids = PaymentTransactionid.ToIntegerList();
            WSCEntities context = new WSCEntities();
            PaymentEntities db = new PaymentEntities();
            List<DataAccess.PaymentTransaction> paymentT = db.PaymentTransaction.Where(x => payids.Contains(x.ID)).ToList();
            List<ServicePayment> userSerPayRecords = context.ServicePayment.Where(x => payids.Contains(x.PaymentTransactionId ?? 0)).ToList();
            foreach (int payid in payids)
            {
                var paS = userSerPayRecords.FirstOrDefault(x => x.PaymentTransactionId == payid);
                var paT = paymentT.FirstOrDefault(x => x.ID == payid);
                if (paS != null)
                {
                    if (paS.IsConfirmed == false || paS.IsConfirmed == null)
                    {
                        count += 1;
                        paS.IsConfirmed = true;
                        paS.IsServiceDelivered = true;
                        paS.PaymentStatus = 4;
                        paS.OrderID = paT.OrderID;
                        paS.PAYID = paT.PaymentID;

                    }
                    if (paT.StatusID != 4)
                    {
                        paT.StatusID = 4;
                        paT.ErrorDescription = "Success";
                    }
                }
                else
                {
                    Registration regid = context.Registration.FirstOrDefault(x => x.Email == paT.UserEmail);
                    var servicepayment = new ServicePayment
                    {

                        ServiceId = 2,
                        MSISDN = regid.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.IsPrimary == true).BookedNumber ?? null,
                        PaymentTransactionId = paT.ID,
                        Amount = paT.Amount,
                        ChannelId = null,
                        CreationDate = DateTime.Now,
                        RegId = regid.ID,
                        PAYID = paT.PaymentID,
                        OrderID = paT.OrderID,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed,
                        IsConfirmed = true,
                        IsServiceDelivered = true,

                    };
                    paT.StatusID = 4;
                    paT.ErrorDescription = "Success";
                    count += 1;
                    context.ServicePayment.Add(servicepayment);

                }


            }



            db.SaveChanges();
            context.SaveChanges();
            response.Count = count;
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;

        }


        public static bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            bool response = false;
            //var responseCode = new ResponseCode();
            int responseCode1 = 1;
            var externalApi = new ExternalApis();
            response = externalApi.ConfirmOneTimeRecharge(paymentTransactionId, orderID, status, out responseCode1);
            responseCode = responseCode1;
            // if(responseCode1 == 0)
            return response;
        }

        public static GetInitialCustomersForCertainPeriodResponse GetInitialCustomersForCertainPeriod(DateTime fromDate, DateTime toDate)
        {
            GetInitialCustomersForCertainPeriodResponse response = new GetInitialCustomersForCertainPeriodResponse();
            var responseCode = 0;
            var externalApi = new ExternalApis();
            response = externalApi.GetInitialCustomersForCertainPeriod(fromDate, toDate, out responseCode);
            if (responseCode == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            return response;
        }

        public static GetCustomerPropertiesResponse GetCustomerProperties(string MSISDN, List<string> properties)
        {
            GetCustomerPropertiesResponse response = new GetCustomerPropertiesResponse();
            int responseCode = 0;
            var externalApi = new ExternalApis();
            response = externalApi.GetCustomerProperties(MSISDN, properties, out responseCode);
            if (responseCode == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -4)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result; ;
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result; ;
            }

            return response;
        }


        public bool IsCustomerDownloadedApp(string MSISDN)
        {
            WSCEntities context = new WSCEntities();
            //Get Booked Number Details 
            Booked_Numbers NumberDetails = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
            if (NumberDetails != null)
            {
                //Get Registration Details 
                Registration UserRegistrtation = context.Registration.FirstOrDefault(x => x.ID == NumberDetails.RegId);
                if (UserRegistrtation != null && UserRegistrtation.Email != null && UserRegistrtation.ChannelID != null)
                {
                    if (UserRegistrtation.ChannelID.ToLower() == "web")
                    {
                        bool UserDevice = context.UserDevices.Any(x => x.RegID == UserRegistrtation.ID && x.ChannelID.ToLower() != "web");
                        return UserDevice;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }


        }

        public static PaymentTestToolResponse PaymentTestTool(string Regids)
        {
            PaymentTestToolResponse Results = new PaymentTestToolResponse();
            int CommitCounte = 0;
            int InitialCounte = 0;
            int CanceldCounte = 0;

            List<int> ListIDs = Regids.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            WSCEntities db = new WSCEntities();

            List<Booked_Numbers> CommitedNumber = db.Booked_Numbers.Where(x => ListIDs.Contains(x.RegId ?? 0) && x.ReservationStatus == 3).ToList();
            List<int> ComitR = CommitedNumber.Select(x => x.RegId ?? 0).ToList();

            foreach (int comitR in ComitR)
            {
                ListIDs.Remove(comitR);
            }


            List<Booked_Numbers> InitialNUmber = db.Booked_Numbers.Where(x => ListIDs.Contains(x.RegId ?? 0) && x.ReservationStatus == 1).ToList();
            List<int> InitialomitR = InitialNUmber.Select(x => x.RegId ?? 0).ToList();

            foreach (int initialomitR in InitialomitR)
            {
                ListIDs.Remove(initialomitR);
            }

            List<Booked_Numbers> CanceldNUmber = db.Booked_Numbers.Where(x => ListIDs.Contains(x.RegId ?? 0) && x.ReservationStatus == 4).OrderByDescending(x => x.ReservationTime).DistinctBy(x => x.RegId).ToList();
            List<int> canceledR = CanceldNUmber.Select(x => x.RegId ?? 0).ToList();

            foreach (int CanceledR in canceledR)
            {
                ListIDs.Remove(CanceledR);
            }



            Results.CommitedNumber = new List<PaymentTestList>();
            Results.InitialNumber = new List<PaymentTestList>();
            Results.CanceledNumber = new List<PaymentTestList>();
            Results.ExpiredNumber = new List<PaymentTestList>();
            foreach (var Cnumber in CommitedNumber)
            {

                PaymentTestList nuberdetails = new PaymentTestList()
                {
                    Regid = Cnumber.RegId ?? 0,
                    Email = Cnumber.Email,
                    MSISDN = Cnumber.BookedNumber,
                    BookedNumberid = Cnumber.ID,
                    Stutas = Cnumber.ReservationStatus ?? 0


                };
                CommitCounte++;
                Results.CommitedNumber.Add(nuberdetails);

            }
            Results.CommitedCounter = CommitCounte;

            foreach (var Innumber in InitialNUmber)
            {

                PaymentTestList nuberdetails = new PaymentTestList()
                {
                    Regid = Innumber.RegId ?? 0,
                    Email = Innumber.Email,
                    MSISDN = Innumber.BookedNumber,
                    BookedNumberid = Innumber.ID,
                    Stutas = Innumber.ReservationStatus ?? 0

                };
                InitialCounte++;
                Results.InitialNumber.Add(nuberdetails);
            }
            Results.InitialCounter = InitialCounte;

            foreach (var canceldNUmber in CanceldNUmber)
            {

                PaymentTestList nuberdetails = new PaymentTestList()
                {
                    Regid = canceldNUmber.RegId ?? 0,
                    Email = canceldNUmber.Email,
                    MSISDN = canceldNUmber.BookedNumber,
                    BookedNumberid = canceldNUmber.ID,
                    Stutas = canceldNUmber.ReservationStatus ?? 0

                };
                CanceldCounte++;
                Results.CanceledNumber.Add(nuberdetails);
            }
            Results.InitialCounter = CanceldCounte;



            return Results;
        }


        public static CustomerIdentityResponse CustomerIdentity(string email)
        {
            CustomerIdentityResponse result = new CustomerIdentityResponse();
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.Email == email);
                if (registration == null)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                    return result;
                }
                else
                {
                    UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == registration.ID);

                    if (userIdentity == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.NoIdentityData].Result;
                        return result;
                    }
                    else
                    {
                        result.IDNumber = userIdentity.IDNumber;
                        result.IDType = userIdentity.IDType;
                        result.FirstName = userIdentity.FirstName;
                        result.SecondName = userIdentity.SecondName;
                        result.ThirdName = userIdentity.ThirdName;
                        result.LastName = userIdentity.LastName;
                        result.DateOfBirth = userIdentity.DateOfBirth;
                        result.ExpiryDate = userIdentity.ExpiryDate;
                        result.ContactNumber = userIdentity.ContactNumber;
                        result.PACINumber = userIdentity.PACINumber;
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return result;
                    }
                }
            }
        }


        public booleanResult ChangeOwner(string UId, string MSISDN, string OldCustomerId, string NewCustomerId)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            ExternalApisObj.ChangeOwner(UId, MSISDN, OldCustomerId, NewCustomerId, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }



        public SavedPlanV2Response GetSavedPlanV2(string MSISDN)
        {
            SavedPlanV2Response Response = new SavedPlanV2Response();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetSavedPlanV2(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public ReservedNumberDetails GetReservedNumberDetails(string MSISDN)
        {
            ReservedNumberDetails Response = new ReservedNumberDetails();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetReservedNumberDetails(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }


        public static booleanResult BlockSIM(string MSISDN, bool block)
        {
            int result = 0;
            booleanResult Result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                if (BookedNumberDetails != null)
                {
                    if (block)
                    {

                        if (BookedNumberDetails.LostSIMsLogs.Count() == 0 || BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced == true)
                        {
                            NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                            if (result == 0)
                            {
                                //if (BookedNumberDetails.LostSIMsLogs.Count() == 0  )
                                //{
                                LostSIMsLogs log = new LostSIMsLogs() { BookedNumberId = BookedNumberDetails.ID, CreationDate = DateTime.Now, IsReplaced = false };
                                db.LostSIMsLogs.Add(log);
                                //}
                                //else
                                //{
                                //    BookedNumberDetails.LostSIMsLogs.FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced =false;
                                //}

                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;


                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                                return Result;
                            }
                        }
                        else
                        {

                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }


                    }
                    else
                    {
                        if (BookedNumberDetails.LostSIMsLogs.Count > 0)
                        {
                            if (BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced == false)
                            {
                                NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                if (result == 0)
                                {
                                    BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced = true;

                                    db.SaveChanges();
                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Result;


                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }


                    }
                }
                else
                {

                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;

                }
            }
        }


        public booleanResult NotifyChangeProductCode(string MSISDN, string ProductCode)
        {
            NobillCommunicator.VMNobillAPIs.AccountData accountDetails = null;
            booleanResult Result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                //CustomerMigrationDetails details = new CustomerMigrationDetails();
                //details.MSISDN = MSISDN;
                //details.PreviousProductCode = BookedNumberDetails?.ProductCode;
                //details.NewProductCode = ProductCode;
                //details.PreviousCRMAccountID = BookedNumberDetails.IsPrimary ? db.Registration.Where(x => x.ID == BookedNumberDetails.RegId).FirstOrDefault()?.CustomerID : BookedNumberDetails?.CRMAccountID;
                //details.RegId = BookedNumberDetails.RegId.Value;

                if (BookedNumberDetails != null)
                {
                    int Code = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                    if (Code == CreditManagementAPIs.NobillSuccessCode)
                    {

                        Core.CRMIntegration.ActivationDetailsResponse crmresponse = Core.CRMIntegration.CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                        if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        {
                            if (BookedNumberDetails.CRMAccountID != null)
                                BookedNumberDetails.CRMAccountID = crmresponse.AccountNo;
                            else
                                BookedNumberDetails.Registration.AccountNumber = crmresponse.AccountNo;

                          //  details.NewCRMAccountID = crmresponse.AccountNo;
                        }


                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + Code);
                    }





                    BookedNumberDetails.ProductCode = ProductCode;
                 //   db.CustomerMigrationDetails.Add(details);
                    db.SaveChanges();
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {

                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;

                }
            }
        }

        #region DealerApp promo reservation services
        public EvaluateDealerAppPromoResponse EvaluateDealerAppPromo(string MSISDN, string promoCode, int DummyID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                EvaluateDealerAppPromoResponse response = new EvaluateDealerAppPromoResponse();
                try
                {
                    if (DummyID <= 0)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DummyIDShouldBeGreaterThanZero].Result;
                        return response;
                    }
                    if (promoCode == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result; ;
                        return response;
                    }
                    var promoCodeData = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    if (promoCodeData == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return response;
                    }
                    int numberOfRedeemedPromotionFromSC, maxNumberOfUses, numberOfRedeemedPromotion, promoForLatersCount;
                    maxNumberOfUses = promoCodeData.MaxNumberOfUses;
                    if ((promoCodeData.MaxNumberOfUses != 0 && promoCodeData.MaxNumberOfUses != -1) && db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == promoCodeData.ID) >= promoCodeData.MaxNumberOfUses)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return response;

                    }
                    if (db.RedeemedPromotion.Count(x => x.PromoCodeID == promoCodeData.ID) >= promoCodeData.MaxNumberOfUses)
                    {
                        if (promoCodeData.MaxNumberOfUses != 0 && promoCodeData.MaxNumberOfUses != -1)
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                            return response;
                        }
                    }
                    if (promoCodeData.PluginCode == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result;
                        return response;
                    }

                    List<string> permissionList = promoCodeData.Permission.ToStringList();
                    List<string> channelList = channles.ToStringList();
                    bool permission = permissionList.Any(s => channelList.Contains(s));
                    if (!permission)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.YouDonotHavePermissionToReserveThisPromoCode].Result;
                        return response;
                    }

                    // DummyId will be unique for each reservation
                    var expiredReservedData = db.DealerAppReservePromo.Where(x => x.DummyID == DummyID).FirstOrDefault();
                    if (expiredReservedData != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.TheReservationAlreadyExist].Result;
                        return response;
                    }
                    var reservedData = db.DealerAppReservePromo.Where(x => x.IsRedeem == true && x.PromoCode == promoCode && x.DummyID == DummyID).FirstOrDefault();
                    if (reservedData != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.TheCustomerAlreadyRedeemedTheCode].Result;
                        return response;
                    }

                    // if there exist active reservation for the same dummy Id, so he will not be able to make new reservation
                    var activeReservedData = db.DealerAppReservePromo.Where(x => x.IsRedeem == false && x.PromoCode == promoCode && x.ExpiryDate > DateTime.Now && x.DummyID == DummyID).FirstOrDefault();
                    if (activeReservedData != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoCodeAlreadyReserved].Result;
                        return response;
                    }

                    numberOfRedeemedPromotion = db.RedeemedPromotion.Where(x => x.PromoCodeID == promoCodeData.ID).Count();

                    promoForLatersCount = db.PromoForLater
                        .Where(x => (x.IsReserved == true && x.PromoCodeID == promoCodeData.ID) && !db.RedeemedPromotion.Any(y => y.RegID == x.RegID && y.PromoCodeID == promoCodeData.ID && x.BookedNumberID == y.BookedNumberID))
                        .Count();

                    numberOfRedeemedPromotionFromSC = promoForLatersCount + numberOfRedeemedPromotion;

                    var numberOfReservationsFromDealerApp = db.DealerAppReservePromo.Where(x => x.PromoCode == promoCode && x.IsRedeem == true || (x.PromoCode == promoCode && x.ExpiryDate < DateTime.Now && x.IsRedeem == false)).Count();
                    if ((numberOfReservationsFromDealerApp + numberOfRedeemedPromotionFromSC) >= maxNumberOfUses)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return response;
                    }

                    DealerAppReservePromo reservePromo = new DealerAppReservePromo()
                    {
                        PromoCode = promoCode,
                        ExpiryDate = Intervalfun(expiryDuration),
                        MSISDN = MSISDN,
                        DummyID = DummyID,
                    };
                    db.DealerAppReservePromo.Add(reservePromo);
                    db.SaveChanges();

                    response.PromoID = promoCodeData.PromoID;
                    response.PluginCode = promoCodeData.PluginCode;

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;


                }
                catch (Exception ex)
                {
                    return new EvaluateDealerAppPromoResponse() { PluginCode = "", PromoID = 0 };

                }
            }
        }
        public booleanResult RedeemDealerAppPromoCode(string MSISDN, string promoCode)
        {
            booleanResult response = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }
                var reservedPromoData = db.DealerAppReservePromo.Where(x => x.MSISDN == MSISDN && x.PromoCode == promoCode && x.IsRedeem == false && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (reservedPromoData == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoReservedPromoToRedeem].Result;
                    return response;
                }
                else
                {
                    reservedPromoData.IsRedeem = true;
                    db.SaveChanges();

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }
            }
        }

        public booleanResult AssignPromo(string MSISDN, int UID, int DummyID)
        {
            booleanResult response = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }
                if (UID <= 0)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.UIDShouldBeGreaterThanZero].Result;
                    return response;
                }
                var reservedData = db.DealerAppReservePromo.Where(x => x.DummyID == DummyID && x.IsRedeem == false && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (reservedData == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.TheReservationNotExist].Result;
                    return response;
                }
                var numberOfReservationsForThisCustomer = db.DealerAppReservePromo.Where(x => x.MSISDN == MSISDN && x.PromoCode == reservedData.PromoCode && x.IsRedeem == false && x.ExpiryDate > DateTime.Now).Count();
                if (numberOfReservationsForThisCustomer > 1)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.TheReservationAlreadyExist].Result;
                    return response;
                }

                reservedData.MSISDN = MSISDN;
                reservedData.UID = UID;
                db.SaveChanges();

                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
        }
        private DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }


        public GetCustomerContactNumberResponse GetCustomerContactNumber(string MSISDN)
        {
            GetCustomerContactNumberResponse response = new GetCustomerContactNumberResponse();
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }

                //---------------------number details------------
                Booked_Numbers numbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                if (numbersDetails == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }

                //---------------------

                //---------------------------CustomerContactInfo
                CustomerContactInfo ContactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == numbersDetails.RegId);
                if (ContactInfo != null)
                {
                    response.ContactNumber = ContactInfo.ContactNumber;
                    response.Email = numbersDetails.Email;

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoContactNumber].Result;
                    return response;
                }
            }

        }

        #endregion
        public booleanResult ReplaceNumberForMNP(string OldMSISDN, string NewMSISDN, string Email, bool IsPortIn)
        {
            booleanResult Response = new booleanResult();
            ExternalApis CheckExistingEmailObj = new ExternalApis();
            bool result = false;
          //  result = CheckExistingEmailObj.ReplaceNumberForMNP(OldMSISDN, NewMSISDN, Email, IsPortIn);
            Response.Response = result ? (new ValidationMsg())[ResponseCode.Success].Result : (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }
        public VanityDetailListResponse GetVanityDetails()
        {
            VanityDetailListResponse response = new VanityDetailListResponse();
            using (WSCEntities db = new WSCEntities())
            {

                response.List = db.VanityLevels.Select(x => new VanityDetail()
                {
                    ID = x.VanityID,
                    Name = x.Description,
                    Price = x.Price,
                    Discount = x.Discount

                }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public IsprimaryResult IsPrimary(string MSISDN)
        {
            IsprimaryResult response = new IsprimaryResult();
            using (WSCEntities db = new WSCEntities())
            {

                bool? isprimary = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.IsPrimary ?? null;
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }


        public DenominationsResponse GetDenominations(string brand)
        {
            DenominationsResponse response = new DenominationsResponse();
            using (WSCEntities db = new WSCEntities())
            {
                response.List = db.PromotionDenominations.Where(y => y.Brand == brand)
                    .Select(x => new DataContact.ExternalApis.Denomination()
                    {
                        Id = x.id,
                        Value = x.Value.Value,
                        Brand = x.Brand
                    }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public GetReservedNumberByCivilIDResponse GetReservedNumbersByCivilID(string CivilID)
        {
            GetReservedNumberByCivilIDResponse response = new GetReservedNumberByCivilIDResponse();
            response.reservedNumbers = new List<string>();
            ExternalApis oExternalApis = new ExternalApis();
            using (WSCEntities db = new WSCEntities())
            {
                int result = 0;
                var lstUserIdentity = db.UserIdentity.Where(x => x.IDNumber == CivilID);
                if (lstUserIdentity != null && lstUserIdentity.Count() > 0)
                {
                    foreach (var item in lstUserIdentity)
                    {
                        var BookedNumbers = oExternalApis.GetMainUserBookedNumbers(item.Registration.Email, out result);
                        List<string> reservedNumbers = BookedNumbers.Select(x => x.MSISDN).ToList();
                        response.reservedNumbers.AddRange(reservedNumbers);
                    }
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidIdentity].Result;
            }
            return response;
        }


        public booleanResult CancelOnboarding(string Email, string MSISDN)
        {

            string deviceId = string.Empty;
            string Url = string.Empty;
            string userIp = (string)HttpClientContext.Get("UserIP");
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            POPlanServices planServices = new POPlanServices();
            booleanResult result = new booleanResult();
            var lstpayment = new List<PaymentItem>();
            string plansList = string.Empty;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    Booked_Numbers UserCommitNumber = new Booked_Numbers();
                    if (!string.IsNullOrEmpty(Email))
                    {
                        UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email &&
                       (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus==(int)ReservationType.initial) &&
                       x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);
                    }
                    else
                    {
                        UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN &&
                       (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber|| x.ReservationStatus == (int)ReservationType.initial) &&
                       x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);
                    }
                    if (UserCommitNumber != null)
                    {
                        NumberBookingAPIs.UnReserveNumber(UserCommitNumber.BookedNumber);
                        var AuthPayment = db.ServicePayment.Where(x => x.MSISDN == UserCommitNumber.BookedNumber && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                        if (AuthPayment == null)
                        {
                            var childNumber = db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == UserCommitNumber.RegId);
                            if (childNumber != null)
                            {
                                AuthPayment = db.ServicePayment.Where(x => x.RegId == childNumber.MainRegId && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                            }
                        }
                        try
                        {
                            if (AuthPayment != null)
                            {
                                var userServicePaymentId = AuthPayment.ID;
                                PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                                UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                UpdateAuthorizeRequest.AuthID = AuthPayment.PAYID;
                                UpdateAuthorizeRequest.Subscribername = null;
                                UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                UpdateAuthorizeRequest.Channel = null;
                                UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + UserCommitNumber.BookedNumber + "_Void";
                                UpdateAuthorizeRequest.Ownertelno = null;
                                UpdateAuthorizeRequest.Ownertown = null;
                                UpdateAuthorizeRequest.Device = null;
                                UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                UpdateAuthorizeRequest.IsSuccess = false;
                                UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                AuthPayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                            }
                        }
                        catch
                        {

                        }
                        var IsThereActiveNumber = db.Booked_Numbers.Any(x => x.RegId == UserCommitNumber.RegId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == UserCommitNumber.RegId && p.IsActive);
                        UserCommitNumber.ReservationStatus = (int)ReservationType.cancel;
                        UserCommitNumber.CancelReservationTime = DateTime.Now;
                        UserCommitNumber.ServicePaymentId = null;
                        var regId = UserRegistrationDetails.ID;
                        if (UserCommitNumber.IsMNP)
                        {
                            UserCommitNumber.MNPStatusID = (int)eMNPStatus.Cancel;
                            UserCommitNumber.IsHidden = true;
                        }
                        if (!IsThereActiveNumber)
                        {
                            UserRegistrationDetails.Email = "";

                            if (UserRegistrationDetails.CustomerEligibililtyID != null)
                            {
                                db.CustomerEligibililty.RemoveRange(db.CustomerEligibililty.Where(x => x.ID == UserRegistrationDetails.CustomerEligibililtyID).AsEnumerable());
                                UserRegistrationDetails.CustomerEligibililtyID = null;
                            }
                            db.CustomerContactInfo.RemoveRange(db.CustomerContactInfo.Where(x => x.RegId == regId).AsEnumerable());
                            var cardTRemove = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive).ToList();
                            if (cardTRemove.Count > 0)
                                db.UserCreditCard.RemoveRange(cardTRemove);
                            var sessionID = db.WSCSessionData.FirstOrDefault(x => x.APIKey == "Email" && x.APIValue == UserCommitNumber.Email)?.SessionID;
                            if (sessionID != null)
                            {
                                db.WSCSessionData.RemoveRange(db.WSCSessionData.Where(x => x.SessionID == sessionID).AsEnumerable());
                                db.WSCSession.Remove(db.WSCSession.FirstOrDefault(x => x.ID == sessionID));
                            }
                        }
                        db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID).AsEnumerable());
                        db.ESimDetails.RemoveRange(db.ESimDetails.Where(x => x.RegID == regId && x.BookedNumberID == UserCommitNumber.ID).AsEnumerable());


                        db.CustomerFlowStatusFlags.RemoveRange(db.CustomerFlowStatusFlags.Where(x => x.RegId == regId).AsEnumerable());
                        var absherDetails = db.AbsherDetails.Where(x => x.RegID == regId && x.IsValid == true).ToList();
                        foreach (var item in absherDetails)
                        {
                            item.IsValid = false;
                        }

                        db.SaveChanges();
                    }
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.BookingCancelled].Result;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }

            }
            return result;
        }

        public void UpdateHBBDeliveryRequest(
   int id,
   string status,
   int ETA = -1,
   bool IsCanceledByDriver = false,
   string DriverCancelationReason = "",
   int DriverCancelationReasonId = -1)
        {
            NotificationEngine notification = new NotificationEngine();

            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest delivery = db.DeliveryRequest.FirstOrDefault(p => p.ID == id);

                if (delivery != null)
                {
                    var mappedStatus = MapHBBStatus(status);

                    // DRIVER COMING
                    if (delivery.DriverComingDateTime == null &&
                        mappedStatus == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_COMING)
                    {
                        delivery.DriverComingDateTime = DateTime.Now;

                        if (ETA > 0)
                        {
                            delivery.DriverArrivingETA = DateTime.Now.AddSeconds(ETA);
                        }

                        delivery.DeliveryStatusId =
                            (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.DriverComing;
                    }

                    // DRIVER HERE
                    if (delivery.DriverHereDateTime == null &&
                        mappedStatus == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE)
                    {
                        delivery.DriverHereDateTime = DateTime.Now;

                        delivery.DeliveryStatusId =
                            (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.DriverHere;

                        Task.Run(() =>
                            notification.CallNotification(
                                "CheckStatus",
                                new PostEventData(),
                                "DeliveryDriverArrived")
                            .GetAwaiter()
                            .GetResult());
                    }

                    // TRIP STARTED
                    if (mappedStatus == CallDeliveryAPIs.DeliverBookingStatus.TRIP_STARTED)
                    {
                        delivery.DeliveryStatusId =
                            (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.DriverComing;
                    }

                    // TRIP ENDED
                    if (delivery.TripEndedDateTime == null &&
                        mappedStatus == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED)
                    {
                        delivery.TripEndedDateTime = DateTime.Now;

                        delivery.DeliveryStatusId =
                            (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                    }

                    // CANCELED
                    if (delivery.DriverCancelationTime == null &&
                        mappedStatus == CallDeliveryAPIs.DeliverBookingStatus.CANCELED &&
                        IsCanceledByDriver)
                    {
                        delivery.DriverCancelationTime = DateTime.Now;
                        delivery.DeliveryClosingReason = 0;
                        delivery.ClosedDateTime = DateTime.Now;

                        delivery.DeliveryStatusId =
                            (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;

                        Task.Run(() =>
                            notification.CallNotification(
                                "CheckStatus",
                                new PostEventData(),
                                "DeliveryCancelledByDriver")
                            .GetAwaiter()
                            .GetResult());

                        if (!string.IsNullOrEmpty(DriverCancelationReason))
                        {
                            delivery.DriverCancelationReason = DriverCancelationReason;

                            if (DriverCancelationReasonId != -1)
                            {
                                delivery.DriverCancellationID = DriverCancelationReasonId;
                            }
                        }
                    }

                    db.SaveChanges();
                }
            }
        }

        private CallDeliveryAPIs.DeliverBookingStatus MapHBBStatus(string status)
        {
            switch (status?.ToLower())
            {
                case "new_order":
                case "pending":
                case "on_hold":
                case "hub_assigned":
                    return CallDeliveryAPIs.DeliverBookingStatus.UPCOMING;

                case "in_picking":
                case "picked":
                case "consolidated":
                case "ready_to_pack":
                case "in_packing":
                case "packed":
                    return CallDeliveryAPIs.DeliverBookingStatus.DRIVER_ASSIGNED;

                case "ready_to_ship":
                    return CallDeliveryAPIs.DeliverBookingStatus.DRIVER_COMING;

                case "shipped":
                    return CallDeliveryAPIs.DeliverBookingStatus.TRIP_STARTED;

                case "delivered":
                    return CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED;

                case "cancelled":
                    return CallDeliveryAPIs.DeliverBookingStatus.CANCELED;

                default:
                    throw new Exception($"Unknown HBB status: {status}");
            }
        }

    }
}



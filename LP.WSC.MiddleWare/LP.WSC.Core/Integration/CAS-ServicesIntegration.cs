using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.CASService;
using LP.WSC.Core.SendEmailPRTGAndCriticalError;
using LP.WSC.Core.ActvationService;
using System.Configuration;

namespace LP.WSC.Core.Integration
{
    public class CAS_ServicesIntegration
    {
        public IdVerificationResponse IsIdVerification(string customerId)
        {
            using (ActvationService.ActivationServiceClient client = new ActvationService.ActivationServiceClient())
            {
                try
                {
                    int customerStatus = 2;
                    ActvationService.IdVerificationResponse result = client.IsIdVerified(customerId);
                    //if (result.Code != "0")
                    //  LP.WSC.Core.Logs.Logs.IntegrationError("CAS-IsCustomerIDVerified", "ErrorCode: " + result.Code + " message: " + result.Message);
                    bool isVerified = false;
                    if (result.CustomerStatus == (int)CustomerStatus.Verified)
                    {
                        isVerified = true;
                        customerStatus = 0;
                    }
                    else if (result.CustomerStatus == (int)CustomerStatus.Expired)
                    {
                        isVerified = true;
                        customerStatus = 1;
                    }
                    return new IdVerificationResponse() { Code = result.Code, Isverified = isVerified, LastDate = result.LastDate, Message = result.Message, CustomerStatus = customerStatus };
                }
                catch (Exception ex)
                {
                    PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_IsCustomerIDVerified, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                    return new IdVerificationResponse();
                }
            }
        }

        public IdVerificationRequest VerificationRequest(string customerID, List<CASService.Document> documents, string email, string firstName, DateTime idExpiryDate, DateTime idIssueDate, string idNumber, CASEnumsIDType idTypeId, string lastName, string nationalityCode, bool renewIDAutomatically, DateTime DateOfBirth)
        {
            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {

                    IdVerificationRequest response = new IdVerificationRequest();
                    CASService.IDVerificationRequest request = new CASService.IDVerificationRequest();
                    request.Customer = new CASService.CustomerInfo() { CustomerID = customerID, Documents = documents, Email = email, FirstName = firstName, IDExpiryDate = idExpiryDate, IDIssueDate = idIssueDate, IDNumber = idNumber, IDType = idTypeId, LastName = lastName, NationalityCode = nationalityCode, RenewIDAutomatically = renewIDAutomatically, DateOfBirth = DateOfBirth, PersonalPhoto = null, Gender = CASEnumsGender.Unknown };
                    request.Source = CASService.CASEnumsSource.SelfCareApp;//selfcare
                    request.Process = CASService.CASEnumsProcess.IDVerification;//activtion or verifecation only
                    BusinessBaseResponse result = client.RequestIDVerification(request);
                    if (result.Code != "0" && result.Code != "36")//36 ==> has been reached the maximum number of activate Sims 
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-VerificationRequest", "ErrorCode: " + result.Code + " message: " + result.Message);
                        PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_RequestIDVerification11, SendEmailPRTGAndCriticalError.Type.generalError, null, result.Code, result.Message, 0);
                    }
                    return new IdVerificationRequest() { Code = result.Code, Message = result.Message };
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_RequestIDVerification11, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return new IdVerificationRequest();
            }
        }




        public UpdateIDResponse ChangeCustomerIdentity(string customerID, List<CASService.Document> documents, string email, string firstName, DateTime idExpiryDate, DateTime idIssueDate, string idNumber, CASEnumsIDType idTypeId, string lastName, string nationalityCode, bool renewIDAutomatically, DateTime DateOfBirth, CASEnumsGender gender, string refernceCode)
        {
            UpdateIDResponse response = new UpdateIDResponse();

            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {

                    CASService.ChangeIdentityRequest request = new CASService.ChangeIdentityRequest()
                    {
                        CustomerID = customerID,
                        Documents = documents,
                        Email = email,
                        FirstName = firstName,
                        IDExpiryDate = idExpiryDate,
                        IDIssueDate = idIssueDate,
                        IDNumber = idNumber,
                        IDType = idTypeId,
                        LastName = lastName,
                        NationalityCode = nationalityCode,
                        RenewIDAutomatically = renewIDAutomatically,
                        DateOfBirth = DateOfBirth,
                        PersonalPhoto = null,
                        Gender = gender,
                        Source = CASEnumsSource.SelfCareApp,//selfcare
                        RequestAppName = "SelfCare",
                        RequestAppHost = "10.10.10.10",
                        RefernceCode = refernceCode

                    };
                    response = client.ChangeCustomerIdentity(request);
                    if (response.Code != "0")
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-ChangeCustomerIdentity", "ErrorCode: " + response.Code + " message: " + response.Message);

                    }
                    return response;
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_RequestIDVerification11, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return response;
            }
        }

        public UpdateIDResponse UpdateCustomerIdentity(string customerID, List<CASService.Document> documents, string email, string firstName, DateTime idExpiryDate, DateTime idIssueDate, string idNumber, CASEnumsIDType idTypeId, string lastName, string nationalityCode, bool renewIDAutomatically, DateTime DateOfBirth, CASEnumsGender gender, string refernceCode)
        {
            UpdateIDResponse response = new UpdateIDResponse();

            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {

                    CASService.UpdateIdentityRequest request = new CASService.UpdateIdentityRequest()
                    {
                        CustomerID = customerID,
                        Documents = documents,
                        Email = email,
                        FirstName = firstName,
                        IDExpiryDate = idExpiryDate,
                        IDIssueDate = idIssueDate,
                        IDNumber = idNumber,
                        IDType = idTypeId,
                        LastName = lastName,
                        NationalityCode = nationalityCode,
                        RenewIDAutomatically = renewIDAutomatically,
                        DateOfBirth = DateOfBirth,
                        PersonalPhoto = null,
                        Gender = gender,
                        Source = CASEnumsSource.SelfCareApp,//selfcare
                        RequestAppName = "SelfCare",
                        RequestAppHost = "10.10.10.10",
                        RefernceCode = refernceCode

                    };
                    response = client.UpdateCustomerIdentity(request);
                    if (response.Code != "0")
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-UpdateCustomerIdentity", "ErrorCode: " + response.Code + " message: " + response.Message);

                    }
                    return response;
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_RequestIDVerification11, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return response;
            }
        }

        public BusinessBaseResponse ResubmitPortINDocuments(string customerID, List<CASService.Document> documents, string email, string firstName, DateTime idExpiryDate, DateTime idIssueDate, string idNumber, CASEnumsIDType idTypeId, string lastName, string nationalityCode, bool renewIDAutomatically, DateTime DateOfBirth, CASEnumsGender gender, string MSISDN, string externalMSISDN, int @operator)
        {
            BusinessBaseResponse response = new BusinessBaseResponse();

            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {

                    CASService.SubmitPortInRequest request = new CASService.SubmitPortInRequest()
                    {
                        CustomerID = customerID,
                        MSISDN = MSISDN,
                        MNPInfo = new MNPInfo
                        {
                            Documents = documents,
                            ExternalMSISDN = externalMSISDN,
                            Operator = @operator
                        },
                        Email = email,
                        CustomerDetails = new CASService.CustomerInfo() { CustomerID = customerID, Documents = documents, Email = email, FirstName = firstName, IDExpiryDate = idExpiryDate, IDIssueDate = idIssueDate, IDNumber = idNumber, IDType = idTypeId, LastName = lastName, NationalityCode = nationalityCode, RenewIDAutomatically = renewIDAutomatically, DateOfBirth = DateOfBirth, PersonalPhoto = null, Gender = gender }

                    };
                    response = client.ResubmitPortINDocuments(request);
                    if (response.Code != "0")
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-ResubmitPortINDocuments", "ErrorCode: " + response.Code + " message: " + response.Message);

                    }
                    return response;
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_RequestIDVerification11, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return response;
            }
        }

        public BusinessBaseResponse NumberChange(NumberChangeRequest NumberChangeRequestobj)
        {
            BusinessBaseResponse NumberChangeResult = null;
            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    NumberChangeResult = client.NumberChange(NumberChangeRequestobj);
                    if (NumberChangeResult.Code != "0")
                    {
                        PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_NumberChange, SendEmailPRTGAndCriticalError.Type.generalError, null, NumberChangeResult.Code, NumberChangeResult.Message, 0);
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-NumberChange", "ErrorCode: " + NumberChangeResult.Code + " message: " + NumberChangeResult.Message);
                    }
                }
                return NumberChangeResult;
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_NumberChange, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return NumberChangeResult;
            }
        }


        public ActivationSIMResponse ActivateSIM(ActivationSIMRequest ActivationSIMRequestobj)
        {
            ActivationSIMResponse ActivationResult = null;
            try
            {

                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    ActivationResult = client.ActivateSIM(ActivationSIMRequestobj);
                    if (ActivationResult.Code != "0")
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-ActivateSIM", "ErrorCode: " + ActivationResult.Code + " message: " + ActivationResult.Message);
                        PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_ActivateSIM, SendEmailPRTGAndCriticalError.Type.generalError, null, ActivationResult.Code, ActivationResult.Message, 0);
                    }
                }
                return ActivationResult;
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_ActivateSIM, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return ActivationResult;
            }
        }


        public BusinessBaseResponse NumberChangeWithMNP(string email)
        {
            BusinessBaseResponse BusinessBaseResponse = null;
            try
            {

                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    BusinessBaseResponse = client.SubmitPortInRequest(email);
                    if (BusinessBaseResponse.Code != "0")
                    {
                        PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_NumberChange, SendEmailPRTGAndCriticalError.Type.generalError, null, BusinessBaseResponse.Code, BusinessBaseResponse.Message, 0);
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-SubmitPortInRequest", "ErrorCode: " + BusinessBaseResponse.Code + " message: " + BusinessBaseResponse.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_NumberChange, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
            }
            return BusinessBaseResponse;
        }


        public VideoVerificationResponse GetVideoVerificationSession(VideoVerificationRequest VideoVerificationRequestobj)
        {
            VideoVerificationResponse BusinessBaseResponse = null;
            try
            {

                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    BusinessBaseResponse = client.GetVideoVerificationSession(VideoVerificationRequestobj);
                    if (BusinessBaseResponse.Code != "0")
                    {
                        PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_GetVideoVerificationSession, SendEmailPRTGAndCriticalError.Type.generalError, null, BusinessBaseResponse.Code, BusinessBaseResponse.Message, 0);
                        LP.WSC.Core.Logs.Logs.IntegrationError("CAS-GetVideoVerificationSession", "ErrorCode: " + BusinessBaseResponse.Code + " message: " + BusinessBaseResponse.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_GetVideoVerificationSession, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
            }
            return BusinessBaseResponse;
        }



        public BusinessBaseResponse TerminateCustomer(string msisdn)
        {
            BusinessBaseResponse BusinessBaseResponse = null;
            try
            {

                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    BusinessBaseResponse = client.TerminateCustomer(msisdn);
                    if (BusinessBaseResponse.Code != "0")
                    {
                        //PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_GetVideoVerificationSession, SendEmailPRTGAndCriticalError.Type.generalError, null, BusinessBaseResponse.Code, BusinessBaseResponse.Message, 0);
                        LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-TerminateCustomer", "ErrorCode: " + BusinessBaseResponse.Code + " message: " + BusinessBaseResponse.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-TerminateCustomer", "ex: " + ex.Message + " message: " + ex.StackTrace);
                //  PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_GetVideoVerificationSession, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
            }
            return BusinessBaseResponse;
        }


        public bool UpdateCustomerEmail(string msisdn, string newEmail)
        {
            try
            {
                using (ActvationService.ActivationServiceClient client = new ActvationService.ActivationServiceClient())
                {
                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                    client.ClientCredentials.UserName.UserName = _activationUsername;
                    client.ClientCredentials.UserName.Password = _activationPassword;

                    client.UpdateEmail(msisdn, newEmail);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-UpdateCustomerEmail", "ex: " + ex.Message + " message: " + ex.StackTrace, "newEmail=" + newEmail);
                //  PRTGAndCriticalError(IntegrationChannel.CAS, IntegrationAPIName.CAS_GetVideoVerificationSession, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, 0);
                return false;
            }
        }

        public void NotifyOfActivationCompletion(string msisdn)
        {
            try
            {

                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    client.NotifyOfActivationCompletionAsync(msisdn);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-NotifyOfActivationCompletion", " msisdn: " + msisdn, ex);
            }

        }

        public IDNumberActivatedSIMsResponse GetIDNumberActivatedSIMs(string idNumber)
        {
            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    return client.GetIDNumberActivatedSIMs(idNumber);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-GetIDNumberActivatedSIMs", " idNumber: " + idNumber, ex);
                return new IDNumberActivatedSIMsResponse();
            }

        }



        public IDNumberActivatedSIMsResponse GetRelatedMSISDNs(string crmCustomerID)
        {
            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    return client.GetRelatedMSISDNs(crmCustomerID);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-GetRelatedMSISDNs", " crmCustomerID: " + crmCustomerID, ex);
                return new IDNumberActivatedSIMsResponse();
            }

        }


        public CustomerMSISDNResponse GetCustomerNumberStatus(string msisdn, string crmCustomerID)
        {
            try
            {
                using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
                {
                    return client.GetCustomerNumberStatus(msisdn, crmCustomerID);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-GetIDNumberActivatedSIMs", "msisdn: " + msisdn, ex);
                return new CustomerMSISDNResponse();
            }

        }

        //public BusinessBaseResponse ChangeProduct(string msisdn, string newProductCode)
        //{
        //    try
        //    {
        //        using (CASService.ActivationSIMClient client = new CASService.ActivationSIMClient())
        //        {
        //            return client.ChangeProduct(msisdn, newProductCode);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LP.WSC.Core.Logs.Logs.ESBErrorLogs("CAS-ChangeProduct", "msisdn: " + msisdn, ex);
        //        return new CustomerMSISDNResponse();
        //    }
        //}

        private void PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel channel, SendEmailPRTGAndCriticalError.IntegrationAPIName APIName, SendEmailPRTGAndCriticalError.Type Type, string exception, string code, string message, int regId)
        {
            using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient Client = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
            {
                Client.RaiseAlarmAsync(channel, APIName, Type, exception, code, message, regId);
            }
        }




    }
}

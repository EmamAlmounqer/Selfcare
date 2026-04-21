using LP.WSC.Core.Logs;
using LP.WSC.Core.SendEmailPRTGAndCriticalError;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataContracts;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using VMSA.Common.AuditLog;
namespace LP.WSC.Core.CRMIntegration
{
    public class CRMWrapper
    {
        private static string _baseAddress = string.Empty;

        static HttpClient client = new HttpClient(new CRMHandler());
        static CRMWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["CRMBaseAddress"];

        }

        public static AddCustomerResponse AddCusomer(AddCustomerRequest oDMSDocument)
        {
            AddCustomerResponse oAddCustomerResponse = new AddCustomerResponse();
            try
            {
               
                HttpClient client = new HttpClient(new CRMHandler());
                client.BaseAddress = new Uri(_baseAddress);


                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/AddCustomer");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oDMSDocument);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = client.SendAsync(request).Result;
                Log("CRM-AddCusomer", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oAddCustomerResponse = JsonConvert.DeserializeObject<AddCustomerResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(IntegrationChannel.CRM, IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.generalError, string.Empty, response.IsSuccessStatusCode.ToString(), string.Empty, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "StatusCode: " + response.StatusCode, response);
                }
                if (oAddCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "ErrorCode: " + oAddCustomerResponse.StatusCode + " message: " + oAddCustomerResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CRM, IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "ErrorCode: " + oAddCustomerResponse.StatusCode + " message: " + ex);
            }

            return oAddCustomerResponse;
        }

        public static UpdateCustomerResponse UpdateCustomer(UpdateCustomerRequest UpdateCustomerRequest)
        {

            UpdateCustomerResponse UpdateCustomerResponse = new UpdateCustomerResponse();
            try
            {
                HttpClient client = new HttpClient(new CRMHandler());

                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "CRMService/UpdateCustomer");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(UpdateCustomerRequest);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-UpdateCustomer", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    UpdateCustomerResponse = JsonConvert.DeserializeObject<UpdateCustomerResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateCustomer", "StatusCode: " + response.StatusCode, response);
                }
                if (UpdateCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateCustomer", "ErrorCode: " + UpdateCustomerResponse.StatusCode + " message: " + UpdateCustomerResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CRM, IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "ErrorCode: " + UpdateCustomerResponse.StatusCode + " message: " + ex);
            }


            return UpdateCustomerResponse;
        }

        public static UpdateNewEmailResponse UpdateNewEmail(UpdateNewEmailRequest updateNewEmailRequest)
        {
            UpdateNewEmailResponse UpdateCustomerResponse = new UpdateNewEmailResponse();
            try
            {
                HttpClient client = new HttpClient(new CRMHandler());

                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/UpdateEmail");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(updateNewEmailRequest);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-UpdateNewEmail", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    UpdateCustomerResponse = JsonConvert.DeserializeObject<UpdateNewEmailResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_UpdateSubscription, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, int.Parse(HttpClientContext.Get("RegId")));
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateNewEmail", "StatusCode: " + response.StatusCode, response);
                }
                if (UpdateCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_UpdateSubscription, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, int.Parse(HttpClientContext.Get("RegId")));
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateNewEmail", "ErrorCode: " + UpdateCustomerResponse.StatusCode + " message: " + UpdateCustomerResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CRM, IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, int.Parse(HttpClientContext.Get("RegId")));
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "ErrorCode: " + UpdateCustomerResponse.StatusCode + " message: " + ex);
            }

            return UpdateCustomerResponse;
        }


        public static AddAccountsResponse AddAccounts(AddAccountsRequest oAddAccounts)
        {
            AddAccountsResponse oAddAccountsResponse = new AddAccountsResponse();
            HttpClient client = new HttpClient(new CRMHandler());

            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/AddAccount");

            var JsonObjDMSDocument = JsonConvert.SerializeObject(oAddAccounts);
            request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER
            HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            Log("CRM-AddAccounts", JsonObjDMSDocument, response);
            try
            {
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oAddAccountsResponse = JsonConvert.DeserializeObject<AddAccountsResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_AddAccounts, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccounts", "StatusCode: " + response.StatusCode, response);
                }
                if (oAddAccountsResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccounts", "ErrorCode: " + oAddAccountsResponse.StatusCode + " message: " + oAddAccountsResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_AddAccounts, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
            }
            return oAddAccountsResponse;
        }


        public static ReadCustomerResponse ReadCustomer(ReadCustomerRequest CustomerID)
        {
            ReadCustomerResponse oAddCustomerResponse = new ReadCustomerResponse();
            try
            {
                HttpClient client = new HttpClient(new CRMHandler());

                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "CRMService/ReadCustomer/" + CustomerID.contactid);

                //var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerID);
                //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = client.SendAsync(request).Result;
                Log("CRM-ReadCustomer", "", response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oAddCustomerResponse = JsonConvert.DeserializeObject<ReadCustomerResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_AddCusomer, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReadCustomer", "StatusCode: " + oAddCustomerResponse.StatusCode, response);
                }
                if (oAddCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReadCustomer", "ErrorCode: " + oAddCustomerResponse.StatusCode + " message: " + oAddCustomerResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_AddCusomer, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReadCustomer", "ErrorCode: " + oAddCustomerResponse.StatusCode + " message: " + ex);
            }

            return oAddCustomerResponse;
        }


        public static DeleteCustomerResponse DeleteCustomer(DeleteCustomerRequest CustomerID)
        {
            DeleteCustomerResponse oReadCustomerResponse = new DeleteCustomerResponse();
            HttpClient client = new HttpClient(new CRMHandler());

            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/DeleteCustomer");

            var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerID);
            request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

            HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            Log("CRM-DeleteCustomer", JsonObjDMSDocument, response);
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                oReadCustomerResponse = JsonConvert.DeserializeObject<DeleteCustomerResponse>(result);
            }
            else
            {
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_DeleteCustomer, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                }
                // Core.PRTGAndCriticalError.Alarm.Initialize(Core.PRTGAndCriticalError.IntegrationChannel.CRM, PRTGAndCriticalError.IntegrationAPIName.CRM_DeleteCustomer, Core.PRTGAndCriticalError.Type.criticalError).RiseAlarm(null, oReadCustomerResponse.StatusCode.ToString(), oReadCustomerResponse.Status, null, () => CustomerID.contactid);
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeleteCustomer", "StatusCode: " + response.StatusCode, response);
            }
            if (oReadCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
            {
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_DeleteCustomer, SendEmailPRTGAndCriticalError.Type.generalError, string.Empty, oReadCustomerResponse.StatusCode.ToString(), oReadCustomerResponse.Status, Utilites.CommonUtilites.getRegId());
                }
                //  Core.PRTGAndCriticalError.Alarm.Initialize(Core.PRTGAndCriticalError.IntegrationChannel.CRM, PRTGAndCriticalError.IntegrationAPIName.CRM_DeleteCustomer, Core.PRTGAndCriticalError.Type.criticalError).RiseAlarm(null, oReadCustomerResponse.StatusCode.ToString(), oReadCustomerResponse.Status, null, () => CustomerID.contactid);
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeleteCustomer", "ErrorCode: " + oReadCustomerResponse.StatusCode + " message: " + oReadCustomerResponse.Status, response);
            }

            return oReadCustomerResponse;
        }

        public static CreateTroubleTicketResponse CreateTroubleTicket(CreateTroubleTicketRequest oTroubleTicke)
        {
            CreateTroubleTicketResponse oCreateTroubleTicketResponse = new CreateTroubleTicketResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/CreateTroubleTicket");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oTroubleTicke);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-CreateTroubleTicket", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oCreateTroubleTicketResponse = JsonConvert.DeserializeObject<CreateTroubleTicketResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_CreateTroubleTicket, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CreateTroubleTicket", "StatusCode: " + response.StatusCode, response);
                }
                if (oCreateTroubleTicketResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CreateTroubleTicket", "ErrorCode: " + oCreateTroubleTicketResponse.StatusCode + " message: " + oCreateTroubleTicketResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_CreateTroubleTicket, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
            }
            return oCreateTroubleTicketResponse;
        }


        public static CRMFlowStatusResponse CRMFlowStatus(CRMFlowStatusRequest oCRMFlowStatus)
        {

            CRMFlowStatusResponse oCRMFlowStatusResponse = new CRMFlowStatusResponse();
            if (!string.IsNullOrEmpty(oCRMFlowStatus.contactid))
            {
                HttpClient client = new HttpClient(new CRMHandler());
                try
                {
                    client.BaseAddress = new Uri(_baseAddress);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/UpdateOnboardingProcess");

                    var JsonObjDMSDocument = JsonConvert.SerializeObject(oCRMFlowStatus);
                    request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                    HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                    Log("CRM-CRMFlowStatus", JsonObjDMSDocument, response);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = response.Content.ReadAsStringAsync().Result;
                        oCRMFlowStatusResponse = JsonConvert.DeserializeObject<CRMFlowStatusResponse>(result);
                    }
                    else
                    {
                        PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_CRMFlowStatus, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CRMFlowStatus", "StatusCode: " + response.StatusCode, response);
                    }
                    if (oCRMFlowStatusResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CRMFlowStatus", "ErrorCode: " + oCRMFlowStatusResponse.StatusCode + " message: " + oCRMFlowStatusResponse.Status, response);
                    }
                }
                catch (Exception ex)
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_CRMFlowStatus, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CRMFlowStatus", "ex: " + ex);
                }
            }
            return oCRMFlowStatusResponse;
        }


        public static OutgoingintlPAYGResponse OutgoingintlPAYG()
        {
            OutgoingintlPAYGResponse oCRMFlowStatusResponse = new OutgoingintlPAYGResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "CRMService/OutgoingintlPAYG");

                //var JsonObjDMSDocument = JsonConvert.SerializeObject(oCRMFlowStatus);
                //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-OutgoingintlPAYG", "", response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oCRMFlowStatusResponse = JsonConvert.DeserializeObject<OutgoingintlPAYGResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "StatusCode: " + response.StatusCode);
                }
                if (oCRMFlowStatusResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "ErrorCode: " + oCRMFlowStatusResponse.StatusCode + " message: " + oCRMFlowStatusResponse.Status);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "ex: " + ex);
            }
            return oCRMFlowStatusResponse;
        }

        public static RoamingintlPAYGResponse RoamingintlPAYG()
        {
            RoamingintlPAYGResponse oRoamingintlPAYGResponse = new RoamingintlPAYGResponse();
            HttpClient client = new HttpClient(new CRMHandler());

            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "CRMService/RoamingintlPAYG2");

            //var JsonObjDMSDocument = JsonConvert.SerializeObject(oCRMFlowStatus);
            //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

            HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            Log("CRM-RoamingintlPAYG", "", response);
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                oRoamingintlPAYGResponse = JsonConvert.DeserializeObject<RoamingintlPAYGResponse>(result);
            }
            else
            {
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                }
                //  Core.PRTGAndCriticalError.Alarm.Initialize(Core.PRTGAndCriticalError.IntegrationChannel.CRM, PRTGAndCriticalError.IntegrationAPIName.CRM_RoamingintlPAYG, Core.PRTGAndCriticalError.Type.criticalError).RiseAlarm(null, oRoamingintlPAYGResponse.StatusCode.ToString(), oRoamingintlPAYGResponse.Status, null);
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-RoamingintlPAYG", "StatusCode: " + response.StatusCode);
            }
            if (oRoamingintlPAYGResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
            {
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, oRoamingintlPAYGResponse.StatusCode.ToString(), oRoamingintlPAYGResponse.Status, Utilites.CommonUtilites.getRegId());
                }
                // Core.PRTGAndCriticalError.Alarm.Initialize(Core.PRTGAndCriticalError.IntegrationChannel.CRM, PRTGAndCriticalError.IntegrationAPIName.CRM_RoamingintlPAYG, Core.PRTGAndCriticalError.Type.generalError).RiseAlarm(null, oRoamingintlPAYGResponse.StatusCode.ToString(), oRoamingintlPAYGResponse.Status, null);
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-RoamingintlPAYG", "ErrorCode: " + oRoamingintlPAYGResponse.StatusCode + " message: " + oRoamingintlPAYGResponse.Status);
            }
            return oRoamingintlPAYGResponse;
        }

        public static RoamingDataPlansResponse RoamingDataPlans()
        {
            RoamingDataPlansResponse oRoamingDataPlansResponse = new RoamingDataPlansResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "CRMService/RoamingDataPlans2");

                //var JsonObjDMSDocument = JsonConvert.SerializeObject(oCRMFlowStatus);
                //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-RoamingDataPlans", "", response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oRoamingDataPlansResponse = JsonConvert.DeserializeObject<RoamingDataPlansResponse>(result);
                }
                else
                {

                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-RoamingDataPlans", "StatusCode: " + response.StatusCode);
                }
                if (oRoamingDataPlansResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-RoamingDataPlans", "ErrorCode: " + oRoamingDataPlansResponse.StatusCode + " message: " + oRoamingDataPlansResponse.Status);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-RoamingDataPlans", "ex: " + ex);
            }
            return oRoamingDataPlansResponse;
        }

        public static UpdateSubscriptionResponse UpdateSubscription(UpdateSubscriptionRequest oUpdateSubscriptionRequest)
        {
            UpdateSubscriptionResponse oUpdateSubscriptionResponse = new UpdateSubscriptionResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/UpdateSubscription");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oUpdateSubscriptionRequest);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-UpdateSubscription", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oUpdateSubscriptionResponse = JsonConvert.DeserializeObject<UpdateSubscriptionResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateSubscription", "StatusCode: " + response.StatusCode);
                }
                if (oUpdateSubscriptionResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateSubscription", "ErrorCode: " + oUpdateSubscriptionResponse.StatusCode + " message: " + oUpdateSubscriptionResponse.Status);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateSubscription", "ex: " + ex);
            }
            return oUpdateSubscriptionResponse;
        }

        public static ReactivateCustomerResponse ReactivateCustomer(ReactivateCustomerRequest oReactivateCustomerRequest)
        {
            ReactivateCustomerResponse oReactivateCustomerResponse = new ReactivateCustomerResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/ReactivateCustomer");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oReactivateCustomerRequest);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-ReactivateCustomer", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oReactivateCustomerResponse = JsonConvert.DeserializeObject<ReactivateCustomerResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer", "StatusCode: " + response.StatusCode, response);
                }
                if (oReactivateCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer", "ErrorCode: " + oReactivateCustomerResponse.StatusCode + " message: " + oReactivateCustomerResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer", "ex: " + ex);
            }
            return oReactivateCustomerResponse;
        }


        private static void PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel channel, SendEmailPRTGAndCriticalError.IntegrationAPIName APIName, SendEmailPRTGAndCriticalError.Type Type, string exception, string code, string message, int regId)
        {
            using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient Client = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
            {

                Client.RaiseAlarmAsync(channel, APIName, Type, exception, code, message, regId);

            }
        }

        public static ActivationDetailsResponse GetActivationDetails(string NobillAccountID)
        {
            ActivationDetailsResponse oActivationDetailsResponse = new ActivationDetailsResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "CRMService/ActivationDetails/" + NobillAccountID);

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oActivationDetailsResponse);
                //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetActivationDetails", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oActivationDetailsResponse = JsonConvert.DeserializeObject<ActivationDetailsResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetActivationDetails", "StatusCode: " + response.StatusCode);
                }
                if (oActivationDetailsResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetActivationDetails", "ErrorCode: " + oActivationDetailsResponse.StatusCode + " message: " + oActivationDetailsResponse.Status);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetActivationDetails", "ex: " + ex);
            }
            return oActivationDetailsResponse;
        }

        public static UpdateSubscriptionResponse DeactivateSIM(string MSISDN)
        {
            UpdateSubscriptionResponse oUpdateSubscriptionResponse = new UpdateSubscriptionResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/DeactivateSIM");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(MSISDN);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-DeactivateSIM", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oUpdateSubscriptionResponse = JsonConvert.DeserializeObject<UpdateSubscriptionResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeactivateSIM", "StatusCode: " + response.StatusCode);
                }
                if (oUpdateSubscriptionResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeactivateSIM", "ErrorCode: " + oUpdateSubscriptionResponse.StatusCode + " message: " + oUpdateSubscriptionResponse.Status);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeactivateSIM", "ex: " + ex);
            }
            return oUpdateSubscriptionResponse;
        }

        public static CleanupOnboardingActivationResponse CleanupOnboardingActivation(CleanupOnboardingActivationRequest oDeleteAccounts)
        {
            CleanupOnboardingActivationResponse oCleanupOnboardingActivationResponse = new CleanupOnboardingActivationResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "crmservice/CleanupOnboardingActivation");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oDeleteAccounts);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-CleanupOnboardingActivation", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oCleanupOnboardingActivationResponse = JsonConvert.DeserializeObject<CleanupOnboardingActivationResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation", "StatusCode: " + response.StatusCode);
                }
                if (oCleanupOnboardingActivationResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation", "ErrorCode: " + oCleanupOnboardingActivationResponse.StatusCode + " message: " + oCleanupOnboardingActivationResponse.Status);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation", "ex: " + ex);
            }
            return oCleanupOnboardingActivationResponse;
        }

        public static AddTicketResponse AddTicket(AddTicketRequest oAddTicket)
        {
            AddTicketResponse oAddTicketResponse = new AddTicketResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/AddTicket");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oAddTicket);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-AddTicket", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oAddTicketResponse = JsonConvert.DeserializeObject<AddTicketResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "StatusCode: " + response.StatusCode);
                }
                if (oAddTicketResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oAddTicketResponse.ErrorCode + " message: " + oAddTicketResponse.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ex: " + ex);
            }
            return oAddTicketResponse;
        }


        public static List<TicketCategories> GetTicketLookups(int brand)
        {
            List<TicketCategories> oGetTicketLookups = new List<TicketCategories>();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "CRMService/GetTicketLookups/"+ brand);

                //var JsonObjDMSDocument = JsonConvert.SerializeObject(oCRMFlowStatus);
                //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetTicketLookups", "", response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetTicketLookups = JsonConvert.DeserializeObject<List<TicketCategories>>(result);


                }
                //else
                //{
                //    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "StatusCode: " + response.StatusCode);
                //}
                //if (oGetTicketLookups.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "ErrorCode: " + oGetTicketLookups.StatusCode + " message: " + oGetTicketLookups.Status);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "ex: " + ex);
            }
            return oGetTicketLookups;
        }

        public static EvaluateCustomerResponse EvaluateCustomer(EvaluateCustomerRequest Customer)
        {
            EvaluateCustomerResponse oEvaluateCustomerResponse = new EvaluateCustomerResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/EvaluateCustomer");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(Customer);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-EvaluateCustomer", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oEvaluateCustomerResponse = JsonConvert.DeserializeObject<EvaluateCustomerResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-EvaluateCustomer", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-EvaluateCustomer", "ex: " + ex);
            }
            return oEvaluateCustomerResponse;
        }

        public static GetContractCreditLimitDetailsResponse GetContractCreditLimitDetails(GetContractCreditLimitDetailsRequest CreditInfo)
        {
            GetContractCreditLimitDetailsResponse oCreditLimitDetailsResponse = new GetContractCreditLimitDetailsResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetContractCreditLimitDetails");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(CreditInfo);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetContractCreditLimitDetails", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oCreditLimitDetailsResponse = JsonConvert.DeserializeObject<GetContractCreditLimitDetailsResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetContractCreditLimitDetails", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetContractCreditLimitDetails", "ex: " + ex);
            }
            return oCreditLimitDetailsResponse;
        }

        public static GetPendingInvoiceDetailsResponse GetPendingInvoiceDetails(GetPendingInvoiceDetailsRequest InvoiceNo)
        {
            GetPendingInvoiceDetailsResponse oPendingInvoiceDetailsResponse = new GetPendingInvoiceDetailsResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetPendingInvoiceDetails");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(InvoiceNo);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetPendingInvoiceDetails", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oPendingInvoiceDetailsResponse = JsonConvert.DeserializeObject<GetPendingInvoiceDetailsResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetPendingInvoiceDetails", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetPendingInvoiceDetails", "ex: " + ex);
            }
            return oPendingInvoiceDetailsResponse;
        }

        public static PaymentAPIResponse PaymentAPI(PaymentAPIRequest Payment)
        {
            Payment.PaymentChannel = "CustomerApp";
            PaymentAPIResponse oPaymentAPIResponse = new PaymentAPIResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/PaymentAPI");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(Payment);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-PaymentAPIResponse", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oPaymentAPIResponse = JsonConvert.DeserializeObject<PaymentAPIResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-PaymentAPIResponse", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-PaymentAPIResponse", "ex: " + ex);
            }
            return oPaymentAPIResponse;
        }

        public static UpdateOOBUAResponse UpdateOOBUA (UpdateOOBUARequest OOBUA)
        {
            UpdateOOBUAResponse oOOBUAResponse = new UpdateOOBUAResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/UpdateOOBUA");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(OOBUA);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-UpdateOOBUA", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oOOBUAResponse = JsonConvert.DeserializeObject<UpdateOOBUAResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateOOBUA", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateOOBUA", "ex: " + ex);
            }
            return oOOBUAResponse;
        }

        public static DownloadBillInvoiceResponse DownloadBillInvoice (DownloadBillInvoiceRequest InvoiceNo)
        {
            DownloadBillInvoiceResponse oDownloadBillInvoiceResponse = new DownloadBillInvoiceResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/DownloadBillInvoice");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(InvoiceNo);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-DownloadBillInvoice", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oDownloadBillInvoiceResponse = JsonConvert.DeserializeObject<DownloadBillInvoiceResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DownloadBillInvoiceResponse", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DownloadBillInvoiceResponse", "ex: " + ex);
            }
            return oDownloadBillInvoiceResponse;
        }

        public static GetInvoicesListResponse GetInvoicesList(GetInvoicesListRequest BillDetails)
        {
            GetInvoicesListResponse oGetInvoicesListResponse = new GetInvoicesListResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetInvoicesList");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(BillDetails);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetInvoicesList", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetInvoicesListResponse = JsonConvert.DeserializeObject<GetInvoicesListResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetInvoicesList", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetInvoicesList", "ex: " + ex);
            }
            return oGetInvoicesListResponse;
        }

        public static GetLastInvoiceUsageResponse GetLastInvoiceUsage (GetLastInvoiceUsageRequest BillDetails)
        {
            GetLastInvoiceUsageResponse oGetLastInvoiceUsage = new GetLastInvoiceUsageResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetLastInvoiceUsage");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(BillDetails);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetLastInvoiceUsage", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetLastInvoiceUsage = JsonConvert.DeserializeObject<GetLastInvoiceUsageResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetInvoicesList", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetInvoicesList", "ex: " + ex);
            }
            return oGetLastInvoiceUsage;
        }


        public static ReconnectResponse Reconnect( ReconnectRequest Info)
        {
            ReconnectResponse oReconnectResponse = new ReconnectResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/Reconnect");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(Info);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-Reconnect", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oReconnectResponse = JsonConvert.DeserializeObject<ReconnectResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-Reconnect", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-Reconnect", "ex: " + ex);
            }
            return oReconnectResponse;
        }


        public static SuspendResponse Suspend(SuspendRequest Info)
        {
            SuspendResponse oSuspendResponse = new SuspendResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/Suspend");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(Info);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-Suspend", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oSuspendResponse = JsonConvert.DeserializeObject<SuspendResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-Suspend", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-Suspend", "ex: " + ex);
            }
            return oSuspendResponse;
        }

        public static GetFullOutstandingAmountResponse FullOutstandingAmount(GetFullOutstandingAmountRequest CustomerDetail)
        {
            GetFullOutstandingAmountResponse oGetFullOutstandingAmountResponse = new GetFullOutstandingAmountResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetFullOutstandingAmount");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerDetail);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetFullOutstandingAmount", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetFullOutstandingAmountResponse = JsonConvert.DeserializeObject<GetFullOutstandingAmountResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetFullOutstandingAmount", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetFullOutstandingAmount", "ex: " + ex);
            }
            return oGetFullOutstandingAmountResponse;
        }

        public static GetDowngradeDetailsResponse GetDowngradeDetails(GetDowngradeDetailsRequest CustomerDetail)
        {
            GetDowngradeDetailsResponse oGetDowngradeDetailsResponse = new GetDowngradeDetailsResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetDowngradeDetails");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerDetail);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetDowngradeDetails", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetDowngradeDetailsResponse = JsonConvert.DeserializeObject<GetDowngradeDetailsResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetDowngradeDetails", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetDowngradeDetails", "ex: " + ex);
            }
            return oGetDowngradeDetailsResponse;
        }

        public static CancelDowngradeResponse CancelDowngrade(CancelDowngradeRequest CustomerDetail)
        {
            CancelDowngradeResponse oCancelDowngradeResponse = new CancelDowngradeResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/CancelDowngrade");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerDetail);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-CancelDowngrade", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oCancelDowngradeResponse = JsonConvert.DeserializeObject<CancelDowngradeResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CancelDowngrade", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CancelDowngrade", "ex: " + ex);
            }
            return oCancelDowngradeResponse;
        }

        public static MigrateResponse MigratePostToPre(MigrateRequest CustomerDetail)
        {
            MigrateResponse oMigrateResponse = new MigrateResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/MigratePostToPre");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerDetail);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-MigratePostToPre", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oMigrateResponse = JsonConvert.DeserializeObject<MigrateResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-MigratePostToPre", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-MigratePostToPre", "ex: " + ex);
            }
            return oMigrateResponse;
        }

        public static MigrateResponse ExchangePricePlan(ExchangePricePlanRequest PlanDetail)
        {
            MigrateResponse oMigrateResponse = new MigrateResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/ExchangePricePlan");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(PlanDetail);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-ExchangePricePlan", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oMigrateResponse = JsonConvert.DeserializeObject<MigrateResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ExchangePricePlan", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ExchangePricePlan", "ex: " + ex);
            }
            return oMigrateResponse;
        }

        public static GetSubscriptionDataResponse GetSubscriptionDataByMSISDN(GetSubscriptionDataRequest MSISDN)
        {
            GetSubscriptionDataResponse oGetSubscriptionDataResponse = new GetSubscriptionDataResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/GetSubscriptionDataByMSISDN");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(MSISDN);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetSubscriptionDataByMSISDN", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetSubscriptionDataResponse = JsonConvert.DeserializeObject<GetSubscriptionDataResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetSubscriptionDataByMSISDN", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-GetSubscriptionDataByMSISDN", "ex: " + ex);
            }
            return oGetSubscriptionDataResponse;
        }

        public static MigrateResponse MigratePreToPost(SecondaryMigrateRequest CustomerDetail)
        {
            MigrateResponse oMigrateResponse = new MigrateResponse();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/MigratePreToPost");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(CustomerDetail);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-MigratePreToPost", JsonObjDMSDocument, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oMigrateResponse = JsonConvert.DeserializeObject<MigrateResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-MigratePreToPost", "StatusCode: " + response.StatusCode);
                }
                //if (oEvaluateCustomerResponse.ErrorCode != LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success.ToString())
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddTicket", "ErrorCode: " + oEvaluateCustomerResponse.ErrorCode + " message: " + oEvaluateCustomerResponse.ErrorMessage);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-MigratePreToPost", "ex: " + ex);
            }
            return oMigrateResponse;
        }

        public static List<CRMPendingInvoiceResponse> GetUnpaidInvoice(string CivilID)
        {
            List<CRMPendingInvoiceResponse> oGetendingInvoice = new List<CRMPendingInvoiceResponse>();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/bills/unpaid");

                var requestBody = JsonConvert.SerializeObject(new { civilId = CivilID });
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-GetUnpaidInvoice", requestBody, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oGetendingInvoice = JsonConvert.DeserializeObject<List<CRMPendingInvoiceResponse>>(result);


                }
                //else
                //{
                //    PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "StatusCode: " + response.StatusCode);
                //}
                //if (oGetTicketLookups.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG", "ErrorCode: " + oGetTicketLookups.StatusCode + " message: " + oGetTicketLookups.Status);
                //}
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_GetUnpaidInvoice, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("GetUnpaidInvoice", "ex: " + ex);
            }
            return oGetendingInvoice;
        }

        public static CRMCheckUnpaidBillsResponse CheckUnpaidBills(string civilId)
        {
            CRMCheckUnpaidBillsResponse result = null;
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/bills/check-unpaid");

                var requestBody = JsonConvert.SerializeObject(new { civilId = civilId });
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                Log("CRM-CheckUnpaidBills", requestBody, response);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    result = JsonConvert.DeserializeObject<CRMCheckUnpaidBillsResponse>(responseContent);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_GetUnpaidInvoice, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckUnpaidBills", "ex: " + ex);
            }
            return result;
        }

        public static async Task<CRMCheckUnpaidBillsResponse> CheckUnpaidBillsAsync(string civilId)
        {
            CRMCheckUnpaidBillsResponse result = null;
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/bills/check-unpaid");

                var requestBody = JsonConvert.SerializeObject(new { civilId = civilId });
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);
                Log("CRM-CheckUnpaidBills", requestBody, response);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    result = JsonConvert.DeserializeObject<CRMCheckUnpaidBillsResponse>(responseContent);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_GetUnpaidInvoice, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckUnpaidBills", "ex: " + ex);
            }
            return result;
        }

        public static async Task<List<CRMPendingInvoiceResponse>> GetUnpaidInvoiceAsync(string civilId)
        {
            List<CRMPendingInvoiceResponse> oGetendingInvoice = new List<CRMPendingInvoiceResponse>();
            HttpClient client = new HttpClient(new CRMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/bills/unpaid");

                var requestBody = JsonConvert.SerializeObject(new { civilId = civilId });
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);
                Log("CRM-GetUnpaidInvoice", requestBody, response);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    oGetendingInvoice = JsonConvert.DeserializeObject<List<CRMPendingInvoiceResponse>>(result);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_GetUnpaidInvoice, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("GetUnpaidInvoice", "ex: " + ex);
            }
            return oGetendingInvoice;
        }

        private static void Log(string _methodName, string Request, HttpResponseMessage response)
        {
            try
            {
                string message = "";
                if (response.Content != null)
                {
                    var responseMessage = new
                    {
                        IsSuccessStatusCode = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode,
                        Result = response.Content.ReadAsStringAsync().Result
                    };

                    message = JsonConvert.SerializeObject(responseMessage);
                }
                else
                {
                    var responseMessage = new
                    {
                        IsSuccessStatusCode = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode,
                        Result = response.ReasonPhrase
                    };

                    message = JsonConvert.SerializeObject(responseMessage);
                }

                var LogObj = new Log
                {
                    Channel = (string)HttpClientContext.Get("ChannelID") ?? "",
                    DateTime = DateTime.Now,
                    Server = System.Environment.MachineName,
                    SessionID = (string)HttpClientContext.Get("SessionId") ?? "",
                    RegID = Utilites.CommonUtilites.getRegId(),
                    Source = _methodName,
                    Message = "",
                    Details = Request,
                    Type = LogsType.Information.ToString(),
                    Data = !string.IsNullOrEmpty(message) ? message : ""
                };

                Task.Run(() =>
                {
                    try
                    {
                        using (LogsEntities db = new LogsEntities())
                        {
                            db.Log.Add(LogObj);
                            db.SaveChanges();
                        }
                    }
                    catch
                    {
                    }
                });
            }
            catch
            {
            }
        }
    }



}

    public class CRMHandler : HttpClientHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //request.Headers.Add("Content-Type", "application/json");
            // Check environment variables first, then fallback to web.config
            string userName = Environment.GetEnvironmentVariable("TYGO_CRM_USERNAME") 
                ?? ConfigurationManager.AppSettings["UserName"];
            string password = Environment.GetEnvironmentVariable("TYGO_CRM_PASSWORD") 
                ?? ConfigurationManager.AppSettings["Password"];
            request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(userName + ":" + password)));
            return base.SendAsync(request, cancellationToken);
        }
    }






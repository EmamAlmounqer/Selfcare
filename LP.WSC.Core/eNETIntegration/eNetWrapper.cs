using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;


namespace LP.WSC.Core.eNETIntegration
{
    public class eNetWrapper
    {
        private static string _baseAddress = string.Empty;

        static eNetWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["eNetBaseAddress"];
        }

        public static eNETAccountVerificationResponse AccountVerification(eNETAccountVerificationRequest eNETAccount)
        {
            eNETAccountVerificationResponse accountVerificationResponse = new eNETAccountVerificationResponse();
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + string.Format("v1/Account/Verification?msisdn={0}&donorId={1}", eNETAccount.MSISDN, eNETAccount.DonorId);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    accountVerificationResponse = JsonConvert.DeserializeObject<eNETAccountVerificationResponse>(result);
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-AccountVerification", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-AccountVerification", "ex: " + ex);
            }
            return accountVerificationResponse;
        }

        public static List<eNETDonorsResponse> DonorsList()
        {
            List<eNETDonorsResponse> donorsResponse = new List<eNETDonorsResponse>();
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + "v1/Donors";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    donorsResponse = JsonConvert.DeserializeObject<List<eNETDonorsResponse>>(result);
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-DonorsList", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-DonorsList", "ex: " + ex);
            }
            return donorsResponse;
        }

        public static string TransactionInitial(eNETTransactionInitialRequest initialTransaction)
        {
            string transactionId = string.Empty;
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + "v1/Transaction/Initial";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                string json = JsonConvert.SerializeObject(initialTransaction);
                StringContent data = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = Task.Run(() => client.PostAsync(url, data)).Result;
                if (response.IsSuccessStatusCode)
                {
                    transactionId = response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-TransactionInitial", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-TransactionInitial", "ex: " + ex);
            }
            return transactionId;
        }

        public static eNETTransactionResponse Transaction(eNETTransactionRequest transaction)
        {
            eNETTransactionResponse accountTransactionResponse = new eNETTransactionResponse();
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + string.Format("v1/Transaction?transactionId={0}", transaction.TransactionId);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    accountTransactionResponse = JsonConvert.DeserializeObject<eNETTransactionResponse>(result);
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-AccountVerification", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-AccountVerification", "ex: " + ex);
            }
            return accountTransactionResponse;
        }

        public static eNETTransactionConfirmationResponse TransactionConfirmation(eNETTransactionConfirmationRequest confirmationTransaction)
        {
            eNETTransactionConfirmationResponse transactionConfirmationResponse = new eNETTransactionConfirmationResponse();
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + string.Format("v1/Transaction/Confirmation?transactionId={0}", confirmationTransaction.TransactionId);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.PostAsync(url, null)).Result;

                if (response.IsSuccessStatusCode)
                {
                    transactionConfirmationResponse.StatusCode = (int)response.StatusCode;
                    transactionConfirmationResponse.Result = response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-TransactionConfirmation", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-TransactionInitial", "ex: " + ex);
            }
            return transactionConfirmationResponse;
        }

        public static eNETTransactionResponse TransactionByMSISDN(eNETTransactionByMSISDNRequest transactionByMSISDN)
        {
            eNETTransactionResponse accountTransactionResponse = new eNETTransactionResponse();
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + string.Format("v1/Transaction/ByMSISDN?msisdn={0}", transactionByMSISDN.MSISDN);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    accountTransactionResponse = JsonConvert.DeserializeObject<eNETTransactionResponse>(result);
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-TransactionByMSISDN", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-TransactionByMSISDN", "ex: " + ex);
            }
            return accountTransactionResponse;
        }


        public static eNETAccountVerificationResponse OutStanding(eNETAccountVerificationRequest eNETAccount)
        {
            eNETAccountVerificationResponse accountVerificationResponse = new eNETAccountVerificationResponse();
            HttpClient client = new HttpClient();
            try
            {
                string url = _baseAddress + string.Format("v1/Account/OutStanding?msisdn={0}&donorId={1}&OTP={2}", eNETAccount.MSISDN, eNETAccount.DonorId, eNETAccount.OTP);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    accountVerificationResponse = JsonConvert.DeserializeObject<eNETAccountVerificationResponse>(result);
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("eNET-OutStanding", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("eNET-OutStanding", "ex: " + ex);
            }
            return accountVerificationResponse;
        }

    }
}

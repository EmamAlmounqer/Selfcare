using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.NotificationContract;
using LP.WSC.DataAccess;
using System.Web.Script.Serialization;
using System.Net.Http.Headers;

namespace LP.WSC.Core.General
{
    [CustomFilter]
    public class ApiControllerMaster : ApiController
    {

        protected T SendResponse<T>(T response, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            if (statusCode != HttpStatusCode.OK)
            {
                var badResponse =
                    new HttpResponseMessage(statusCode)
                    {
                        Content = new StringContent(JsonConvert.SerializeObject(response), Encoding.UTF8, "application/json")
                    };

                if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                    HttpClientContext.Add("ResponseCode", ((WebAPIResponse)Convert.ChangeType(response, typeof(WebAPIResponse))).ErrorCode.ToString());

                ////throw new HttpResponseException(badResponse);

            }

            if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                HttpClientContext.Add("ResponseCode", "8");

            return response;
        }

        //protected override void Dispose(bool disposing)
        //{
        //    //AfterCall(HttpClientContext.Get("MethodName"));
        //}

        //public void AfterCall(string operationName/*, object returnValue*/)
        //{
        //    PostEventData postEventData = new PostEventData();
        //    string ResponseCode = string.Empty;
        //    string uniqueDeviceId = string.Empty;
        //    try
        //    {
        //        if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
        //            uniqueDeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
        //        //if (!string.IsNullOrEmpty(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
        //        //{
        //        //    uniqueDeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
        //        //}
        //    }
        //    catch { };

        //    string items = string.Empty;
        //    List<string> strList = NotificationAPIs.ToString().Split(',').ToList();
        //    if (strList != null)
        //    {
        //        items = strList.Find(item => item == operationName);
        //        if (!string.IsNullOrEmpty(items))
        //        {
        //            //ResponseCode = ((ReturnResponse)returnValue).Response.Code.ToString();

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("BookedNumber")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "BookedNumber", Value = HttpClientContext.Get("BookedNumber") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Card_ExpiryDate")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "Card_ExpiryDate", Value = HttpClientContext.Get("Card_ExpiryDate") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("URl_VerificationCode_DP")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "URl_VerificationCode_DP", Value = HttpClientContext.Get("URl_VerificationCode_DP") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("URl_ForgotPassword_DP")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "URl_ForgotPassword_DP", Value = HttpClientContext.Get("URl_ForgotPassword_DP") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("SensitiveActionName")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "SensitiveActionName", Value = HttpClientContext.Get("SensitiveActionName") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_Data")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_Data", Value = HttpClientContext.Get("RT7_Data") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_local_Min")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_local_Min", Value = HttpClientContext.Get("RT7_local_Min") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_International_Min")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_International_Min", Value = HttpClientContext.Get("RT7_International_Min") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_Data_Price")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_Data_Price", Value = HttpClientContext.Get("RT7_Data_Price") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_local_Min_Price")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_local_Min_Price", Value = HttpClientContext.Get("RT7_local_Min_Price") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_International_Min_Price")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_International_Min_Price", Value = HttpClientContext.Get("RT7_International_Min_Price") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_Total_Price")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "RT7_Total_Price", Value = HttpClientContext.Get("RT7_Total_Price") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_AddPaymentDetails_URL")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DP_AddPaymentDetails_URL", Value = HttpClientContext.Get("DP_AddPaymentDetails_URL") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_GetYourNewSim_URl")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DP_GetYourNewSim_URl", Value = HttpClientContext.Get("DP_GetYourNewSim_URl") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_BuilsYourPlan_URL")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DP_BuilsYourPlan_URL", Value = HttpClientContext.Get("DP_BuilsYourPlan_URL") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_UpdatePaymentDetails_URL")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DP_UpdatePaymentDetails_URL", Value = HttpClientContext.Get("DP_UpdatePaymentDetails_URL") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("BookingCode")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "BookingCode", Value = HttpClientContext.Get("BookingCode") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Last4DigitCreditCard")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "Last4DigitCreditCard", Value = HttpClientContext.Get("Last4DigitCreditCard") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("URl_UpdateEmail_DP")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "URl_UpdateEmail_DP", Value = HttpClientContext.Get("URl_UpdateEmail_DP") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("NewEmail")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "NewEmail", Value = HttpClientContext.Get("NewEmail") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("MNPExternalNumber")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "MNPExternalNumber", Value = HttpClientContext.Get("MNPExternalNumber") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DMSId")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DMSId", Value = HttpClientContext.Get("DMSId") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Attachment_Filename")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "Attachment_Filename", Value = HttpClientContext.Get("Attachment_Filename") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("OldEmail")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "OldEmail", Value = HttpClientContext.Get("OldEmail") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DATABONUS")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DATABONUS", Value = HttpClientContext.Get("DATABONUS") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("VATApplied")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "VATApplied", Value = HttpClientContext.Get("VATApplied") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("InvoiceNumber")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "InvoiceNumber", Value = HttpClientContext.Get("InvoiceNumber") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("IsDoubleData")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "IsDoubleData", Value = HttpClientContext.Get("IsDoubleData") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("SCHEDULEDTERMINATIONDATE")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "SCHEDULEDTERMINATIONDATE", Value = HttpClientContext.Get("SCHEDULEDTERMINATIONDATE") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("CC_EmailAddress")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "CC_EmailAddress", Value = HttpClientContext.Get("CC_EmailAddress") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("ReporterUserEmail")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "ReporterUserEmail", Value = HttpClientContext.Get("ReporterUserEmail") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Location_Type")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "Location_Type", Value = HttpClientContext.Get("Location_Type") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("ProblemDescription")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "ProblemDescription", Value = HttpClientContext.Get("ProblemDescription") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Longitude")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "Longitude", Value = HttpClientContext.Get("Longitude") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Latitude")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "Latitude", Value = HttpClientContext.Get("Latitude") });
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_Verification_VVIP_URL")))
        //                postEventData.EventParam.Add(new EventParam() { Name = "DP_Verification_VVIP_URL", Value = HttpClientContext.Get("DP_Verification_VVIP_URL") });

        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
        //            {
        //                ResponseCode = HttpClientContext.Get("ResponseCode");
        //            }
        //            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //            {
        //                uniqueDeviceId = ClientContext.Instance["Email"].Trim();
        //            }
        //            else
        //            {
        //                if (!string.IsNullOrEmpty(HttpClientContext.Get("uniqueDeviceId")))
        //                {
        //                    uniqueDeviceId = HttpClientContext.Get("uniqueDeviceId");
        //                }
        //            }
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("SCHEDULETIME")))
        //            {
        //                CallNotification(operationName, postEventData, uniqueDeviceId, Convert.ToInt32(ResponseCode)).GetAwaiter().GetResult();
        //                postEventData.EventParam.Add(new EventParam() { Name = "SCHEDULETIME", Value = HttpClientContext.Get("SCHEDULETIME") });
        //                Task.Run(async () => await CallNotification(operationName, postEventData, uniqueDeviceId, Convert.ToInt32(ResponseCode)));
        //            }
        //            else
        //            {
        //                Task.Run(async () => await CallNotification(operationName, postEventData, uniqueDeviceId, Convert.ToInt32(ResponseCode)));
        //            }
        //        }
        //    }
        //}

        //private async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, int responseStatusCode = 8, int systemCallerId = 1)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        CustomerPreferencesLogs log = new CustomerPreferencesLogs();
        //        log.AIPName = apiName;
        //        log.datetime = DateTime.Now;
        //        log.Request = "apiName=" + apiName;
        //        log.Request += new JavaScriptSerializer().Serialize(postEventData);
        //        log.Request += ",";
        //        log.Request += "uniqueDeviceId=" + uniqueDeviceId + ",";
        //        log.Request += "responseStatusCode=" + responseStatusCode;
        //        try
        //        {
        //            using (var client = new HttpClient())
        //            {
        //                client.BaseAddress = new Uri(NotificationURL);
        //                client.DefaultRequestHeaders.Accept.Clear();
        //                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //                HttpResponseMessage response = await client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/SendNotificationByApiName?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId), postEventData);
        //                response.EnsureSuccessStatusCode();

        //                log.Response = response.StatusCode.ToString();

        //                if (response.IsSuccessStatusCode)
        //                {
        //                    db.CustomerPreferencesLogs.Add(log);
        //                    db.SaveChanges();
        //                    return true;
        //                }
        //                db.CustomerPreferencesLogs.Add(log);
        //                db.SaveChanges();
        //                return false;
        //            }
        //        }
        //        catch (HttpRequestException e)
        //        {
        //            log.Exception = e.ToString();

        //            db.CustomerPreferencesLogs.Add(log);
        //            db.SaveChanges();
        //            return false;
        //        }
        //        catch (Exception ex)
        //        {
        //            log.Exception = ex.ToString();
        //            db.CustomerPreferencesLogs.Add(log);
        //            db.SaveChanges();
        //            return false;
        //        }

        //    }

        //}
    }
}


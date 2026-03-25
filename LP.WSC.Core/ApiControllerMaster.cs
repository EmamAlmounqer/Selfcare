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
        private static HttpResponseMessage CreateErrorHttpResponseMessage<T>(T response, HttpStatusCode statusCode)
        {
            var message = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(JsonConvert.SerializeObject(response), Encoding.UTF8, "application/json")
            };

            if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                HttpClientContext.Add("ResponseCode", ((WebAPIResponse)Convert.ChangeType(response, typeof(WebAPIResponse))).ErrorCode.ToString());

            return message;
        }

        /// <summary>
        /// Non-throwing counterpart to <see cref="SendResponse{T}"/> for error statuses; use with <c>return</c> inside <c>try</c> when <c>catch (Exception)</c> would swallow <see cref="HttpResponseException"/>.
        /// </summary>
        protected IHttpActionResult ErrorResponse<T>(T response, HttpStatusCode statusCode)
        {
            if (statusCode == HttpStatusCode.OK)
            {
                if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                    HttpClientContext.Add("ResponseCode", "8");
                return Ok(response);
            }

            return ResponseMessage(CreateErrorHttpResponseMessage(response, statusCode));
        }

        protected T SendResponse<T>(T response, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            //500 and 200 is only handled
            //if 200 with error code and errrormessage it does send that
            // can only send error codes if the api status code is 200
            if (statusCode != HttpStatusCode.OK)
            {
                        var badResponse =
                        new HttpResponseMessage(statusCode)
                        {
                            Content = new StringContent(JsonConvert.SerializeObject(response), Encoding.UTF8, "application/json")
                        };

                        if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                            HttpClientContext.Add("ResponseCode", ((WebAPIResponse)Convert.ChangeType(response, typeof(WebAPIResponse))).ErrorCode.ToString());

                        throw new HttpResponseException(badResponse);

            }

            if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                HttpClientContext.Add("ResponseCode", "8");

            return response;
        }

        /// <summary>
        /// Generic exception handler usable by all controllers
        /// </summary>
        protected void HandleException<TResponse>(
            Exception ex,
            ref TResponse response,
            ref WebAPIResponse failedResponse)
            where TResponse : class
        {
            if (ex is SessionTimeOutException)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                SetValidationResponse(ref response, ResponseCode.SessionTimeOut);
                failedResponse = BuildFailedResponse(response);
                SendResponse(failedResponse, HttpStatusCode.Unauthorized);
            }
            else if (ex is UnAuthorizedException)
            {
                var unauthorizedEx = (UnAuthorizedException)ex;
                SetValidationResponse(ref response, unauthorizedEx._ResponseCode);
                failedResponse = BuildFailedResponse(response);
                SendResponse(failedResponse, HttpStatusCode.Unauthorized);
            }
            else if (ex is LoginIdExpireException)
            {
                SetValidationResponse(ref response, ResponseCode.LoginIdExpired);
                failedResponse = BuildFailedResponse(response);
                SendResponse(failedResponse, HttpStatusCode.Unauthorized);
            }
            else
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                SetValidationResponse(ref response, ResponseCode.LpGeneralerror);
            }
        }

        /// <summary>
        /// Sets response.Response using reflection
        /// </summary>
        private void SetValidationResponse<TResponse>(
            ref TResponse response,
            ResponseCode responseCode)
            where TResponse : class
        {
            var responseProp = typeof(TResponse).GetProperty("Response");
            if (responseProp == null)
                return;

            var validationResult = (new ValidationMsg())[responseCode].Result;
            responseProp.SetValue(response, validationResult, null);
        }

        /// <summary>
        /// Builds WebAPIResponse from response.Response
        /// </summary>
        private WebAPIResponse BuildFailedResponse<TResponse>(TResponse response)
            where TResponse : class
        {
            var responseProp = typeof(TResponse).GetProperty("Response");
            if (responseProp == null)
                return null;

            var validationResponse = responseProp.GetValue(response, null);
            if (validationResponse == null)
                return null;

            var codeProp = validationResponse.GetType().GetProperty("Code");
            var msgProp = validationResponse.GetType().GetProperty("ErrorMessage");

            return new WebAPIResponse
            {
                ErrorCode = (int)codeProp.GetValue(validationResponse, null),
                ErrorMessage = (string)msgProp.GetValue(validationResponse, null)
            };
        }

    }
}

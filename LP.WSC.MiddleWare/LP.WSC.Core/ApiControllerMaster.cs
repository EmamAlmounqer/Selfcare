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

                throw new HttpResponseException(badResponse);

            }

            if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                HttpClientContext.Add("ResponseCode", "8");

            return response;
        }
    }
}


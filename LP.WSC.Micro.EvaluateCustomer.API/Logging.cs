using RestSharp.Serialization.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace LP.WSC.Micro.EvaluateCustomer.API
{
    public class Logging
    {
        public static async void Log(string CustomerID,object Response, Exception exception)
        {
            var HttpRequest = HttpContext.Current.Request;
            var requestLog = new
            {
                Method = HttpRequest.HttpMethod,
                Url = HttpRequest.Url.ToString(),
                Headers = HttpRequest.Headers,
                Body = new StreamReader(HttpRequest.InputStream).ReadToEnd()
            };

            JsonSerializer jsonSerializer = new JsonSerializer();
            var request = jsonSerializer.Serialize(requestLog);
            var response = "";
            if (exception != null)
            {
                StringBuilder details = new StringBuilder("");
                details.Append(exception?.ToString());
                exception = exception?.InnerException;

                while (exception != null)
                {
                    details.AppendLine("-----------------------------------------------");
                    details.AppendLine("Inner exception:");
                    details.Append(exception.ToString());
                }
                response = details.ToString();
            }
            else
            {
                response = jsonSerializer.Serialize(Response);
            }
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                db.Logs.Add(new Log
                {
                    Request= request,
                    Response= response,
                    CustomerID=CustomerID,
                    Timestamp=DateTime.Now
                });
                db.SaveChanges();
            }
        }
    }
}
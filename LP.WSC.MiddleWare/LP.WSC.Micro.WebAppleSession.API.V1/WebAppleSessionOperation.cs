using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.WebAppleSession;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Hosting;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.Serialization;
using static LP.WSC.Core.CRMIntegration.CRMEnums;

namespace LP.WSC.Micro.WebAppleSession.API.V1
{
    public class WebAppleSessionOperation : OperationBase
    {

        private static string P12File = ConfigurationManager.AppSettings["P12File"];
        private static string AppleUrl = ConfigurationManager.AppSettings["AppleUrl"];
        private static string merchantIdentifier = ConfigurationManager.AppSettings["merchantIdentifier"];
        private static string displayName = ConfigurationManager.AppSettings["displayName"];
        private static string initiative = ConfigurationManager.AppSettings["initiative"];
        private static string initiativeContext = ConfigurationManager.AppSettings["initiativeContext"];

        public StartAppleSessionForWebResponse StartAppleSessionForWeb()
        {
            StartAppleSessionForWebResponse results = new StartAppleSessionForWebResponse();

            try
            {
                X509Certificate2Collection certificates = new X509Certificate2Collection();
                certificates.Import(P12File, "", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);

                ServicePointManager.ServerCertificateValidationCallback = (a, b, c, d) => true;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(AppleUrl);
                req.AllowAutoRedirect = true;
                req.ClientCertificates = certificates;
                req.Method = "POST";
                req.ContentType = "application/json";

                string postData = string.Format("{{\"merchantIdentifier\":\"{0}\",\"displayName\":\"{1}\",\"initiative\":\"{2}\",\"initiativeContext\":\"{3}\"}}", merchantIdentifier, displayName, initiative, initiativeContext);
                byte[] postBytes = Encoding.UTF8.GetBytes(postData);

                req.ContentLength = postBytes.Length;

                Stream postStream = req.GetRequestStream();
                postStream.Write(postBytes, 0, postBytes.Length);
                postStream.Flush();
                postStream.Close();
                WebResponse resp = req.GetResponse();

                Stream stream = resp.GetResponseStream();
                using (StreamReader reader = new StreamReader(stream))
                {
                    string line = reader.ReadLine();
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    dynamic result = ser.Deserialize<dynamic>(line);

                    results.merchantSessionIdentifier = result["merchantSessionIdentifier"];
                    results.epochTimestamp = result["epochTimestamp"];
                    results.expiresAt = result["expiresAt"];
                    results.nonce = result["nonce"];
                    results.merchantIdentifier = result["merchantIdentifier"];
                    results.domainName = result["domainName"];
                    results.displayName = result["displayName"];
                    results.signature = result["signature"];
                    results.operationalAnalyticsIdentifier = result["operationalAnalyticsIdentifier"];
                    results.retries = result["retries"];
                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    //Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(line);
                }

                stream.Close();
            }
            catch (Exception e)
            {
                results.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                results.merchantSessionIdentifier = null;
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-StartAppleSessionForWeb", "ErrorCode: " + e + " message: " + e);
            }

            return results;
        }
    }
}
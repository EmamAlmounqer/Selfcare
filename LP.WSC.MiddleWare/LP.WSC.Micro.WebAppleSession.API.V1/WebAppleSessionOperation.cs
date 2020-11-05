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
        private static string P12P12FileandKeyFile = ConfigurationManager.AppSettings["P12FileandKey"];
        private static string cir = ConfigurationManager.AppSettings["cir"];
        private static string Key = ConfigurationManager.AppSettings["Key"];
        private static string P12File = ConfigurationManager.AppSettings["P12File"];


        public StartAppleSessionForWebResponse StartAppleSessionForWeb()
        {
            StartAppleSessionForWebResponse results = new StartAppleSessionForWebResponse();


            //try
            //{
            //    X509Certificate2Collection certificates = new X509Certificate2Collection();
            //    certificates.Import(certName, password, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            //    ServicePointManager.ServerCertificateValidationCallback = (a, b, c, d) => true;
            //    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(host);
            //    req.AllowAutoRedirect = true;
            //    req.ClientCertificates = certificates;
            //    req.Method = "POST";
            //    req.ContentType = "application/x-www-form-urlencoded";
            //    req.ClientCertificates.Add(X509Certificate.CreateFromCertFile("c:\\client_certificate.p12"));
            //    req.
            //    string postData = "login-form-type=cert";
            //    byte[] postBytes = Encoding.UTF8.GetBytes(postData);
            //    req.ContentLength = postBytes.Length;

            //    Stream postStream = req.GetRequestStream();
            //    postStream.Write(postBytes, 0, postBytes.Length);
            //    postStream.Flush();
            //    postStream.Close();
            //    WebResponse resp = req.GetResponse();

            //    Stream stream = resp.GetResponseStream();
            //    using (StreamReader reader = new StreamReader(stream))
            //    {
            //        string line = reader.ReadLine();
            //        while (line != null)
            //        {
            //            Console.WriteLine(line);
            //            line = reader.ReadLine();
            //        }
            //    }

            //    stream.Close();
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e);
            //}

            //try
            //{
            //    ServicePointManager.Expect100Continue = true;
            //    ServicePointManager.DefaultConnectionLimit = 9999;
            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;
            //    X509Certificate2Collection certificates = new X509Certificate2Collection();
            //    certificates.Import(@cir, @Key, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            //    IRestResponse response = null;
            //    RestClient client = new RestClient("https://apple-pay-gateway-cert.apple.com/paymentservices");
            //    RestRequest request = new RestRequest("/startSession", Method.POST);
            //    client.ClientCertificates = certificates;
            //    client.ClientCertificates.Add(X509Certificate.CreateFromCertFile(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @P12P12FileandKeyFile)));
            //    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            //    request.AddBody("merchantIdentifier", "merchant.com.applepay.virginmobile");
            //    request.AddBody("displayName", "MyStore");
            //    request.AddBody("initiative", "web");
            //    request.AddBody("initiativeContext", "mystore.example.com");
            //    response = client.Execute(request);
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e);
            //}



            // Handle any certificate errors on the certificate from the server.
            //try
            //{
            //    ServicePointManager.Expect100Continue = true;
            //    ServicePointManager.DefaultConnectionLimit = 9999;
            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;
            //    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            //    string uri = "https://apple-pay-gateway-cert.apple.com/paymentservices/startSession";
            //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
            //    request.ProtocolVersion = HttpVersion.Version11;
            //    request.KeepAlive = true;

            //    request.Method = "POST";

            //    request.Accept = "*/*";
            //    //X509Certificate cert = X509Certificate.CreateFromCertFile(@P12P12FileandKeyFile);
            //    //request.ClientCertificates = new X509CertificateCollection() { cert };
            //    //var certificate = new X509Certificate2(cert, pass, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);

            //    X509Certificate cert = X509Certificate.CreateFromCertFile(@P12P12FileandKeyFile);
            //    cert.Import(@P12P12FileandKeyFile, "", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
            //    request.ClientCertificates = new X509CertificateCollection() { cert };

            //    body body = new body()
            //    {
            //        merchantIdentifier = "merchant.com.applepay.virginmobile",
            //        displayName = "MyStore",
            //        initiative = "web",
            //        initiativeContext = "mystore.example.com"
            //    };



            //    string str = "POST DATA";
            //    byte[] postBytes = Encoding.UTF8.GetBytes(str);
            //    request.ContentType = "application/json";
            //    //request.UserAgent = "Mozilla/4.0 (compatible; MSIE 7.0; Windows NT 5.1; .NET CLR 2.0.50727; .NET CLR 1.1.4322; InfoPath.1)";


            //    //request.ContentLength = postBytes.Length;
            //    string requestBody = string.Format("{{\"merchantIdentifier\":\"{0}\",\"displayName\":\"{1}\",\"initiative\":\"{2}\",\"initiativeContext\":\"{3}\"}}", body.merchantIdentifier, body.displayName, body.initiative, body.initiativeContext);
            //    byte[] byteArray = Encoding.UTF8.GetBytes(requestBody);
            //    request.ContentLength = byteArray.Length;
            //    Stream postStream = request.GetRequestStream();
            //    postStream.Write(byteArray, 0, byteArray.Length);
            //    postStream.Close();
            //    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e);
            //}




            //try
            //{
            //    var client = new RestClient("https://apple-pay-gateway-cert.apple.com/paymentservices/startSession");

            //    //ServicePointManager.Expect100Continue = true;
            //    //ServicePointManager.DefaultConnectionLimit = 9999;
            //    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;
            //    if (!File.Exists(@P12P12FileandKeyFile))
            //    {
            //        throw new Exception(string.Format("The specified certificate file does not exist: {0}", @P12P12FileandKeyFile));
            //    }
            //    // var certFile = Path.Combine(@cir, "certificate.pfx");
            //    // X509Certificate2 certificate = new X509Certificate2(certFile, onboard.authentication.secret);
            //    // client.ClientCertificates = new X509CertificateCollection() { certificate };
            //    X509Certificate cert = X509Certificate.CreateFromCertFile(@P12P12FileandKeyFile);
            //    client.ClientCertificates = new X509CertificateCollection() { cert };
            //    var certificate = new X509Certificate2(cert, pass, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);

            //    // client.ClientCertificates.Add(X509Certificate.CreateFromCertFile(@P12P12FileandKeyFile));
            //    //client.Proxy = new WebProxy();
            //    var restrequest = new RestRequest(Method.POST);

            //    restrequest.AddHeader("Cache-Control", "no-cache");
            //    restrequest.AddHeader("Accept", "application/json");
            //    restrequest.AddHeader("Content-Type", "application/json");
            //    restrequest.AddParameter("merchantIdentifier", "merchant.com.applepay.virginmobile", ParameterType.RequestBody);
            //    restrequest.AddParameter("displayName", "MyStore", ParameterType.RequestBody);
            //    restrequest.AddParameter("initiative", "web", ParameterType.RequestBody);
            //    restrequest.AddParameter("initiativeContext", "mystore.example.com", ParameterType.RequestBody);
            //    IRestResponse response = client.Execute(restrequest);

            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e);
            //}
            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                | SecurityProtocolType.Tls11
                | SecurityProtocolType.Tls12
                | SecurityProtocolType.Ssl3;
               
                string header = "application/json";
                body body = new body()
                {
                    merchantIdentifier = "merchant.com.applepay.virginmobile",
                    displayName = "MyStore",
                    initiative = "web",
                    initiativeContext = "mystore.example.com"
                };
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                var client = new System.Net.WebClient();
                client.Encoding = Encoding.UTF8;
                var uri = "https://apple-pay-gateway-cert.apple.com/paymentservices/startSession";
                var content = new NameValueCollection();

                content["method"] = "POST";
                content["cert"] = System.IO.File.ReadAllText(@cir,Encoding.UTF8 ); 
                content["key"] = System.IO.File.ReadAllText(@Key, Encoding.UTF8);
                content["headers"] = string.Format("{{\"Content-Type\":\"{0}\"}}", header);
                content["body"] = string.Format("{{\"merchantIdentifier\":\"{0}\",\"displayName\":\"{1}\",\"initiative\":\"{2}\",\"initiativeContext\":\"{3}\"}}", body.merchantIdentifier, body.displayName, body.initiative, body.initiativeContext);
                string response = null;
                response = Encoding.UTF8.GetString(client.UploadValues(uri, "POST", content));
                JavaScriptSerializer ser = new JavaScriptSerializer();
                var result = ser.Deserialize<dynamic>(response);


                results.SessionTokenId = null;
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return results;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            results.SessionTokenId = null;
            results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return results;
        }
    }
}
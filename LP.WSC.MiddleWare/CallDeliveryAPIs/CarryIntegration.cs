using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using CallDeliveryAPIs.CarryDataContracts;
namespace CallDeliveryAPIs
{
    public class CarryIntegration
    {

        private static string _releam = ConfigurationManager.AppSettings["_releam"];
        private static string _url = @ConfigurationManager.AppSettings["_url"]; //Config
        static string _httpMethod = "POST";
        private static OAuth.Manager _oauth;
        static CarryIntegration()
        {
            string accessToken = ConfigurationManager.AppSettings["accessToken"];            //Config
            string accessTokenSecret = ConfigurationManager.AppSettings["accessTokenSecret"];      //Config
            string consumerKey = ConfigurationManager.AppSettings["consumerKey"];            //Config
            string consumerSecret = ConfigurationManager.AppSettings["consumerSecret"];         //Config

            _oauth = new OAuth.Manager(consumerKey, consumerSecret, accessToken, accessTokenSecret);
        }
        public static BaseResponse CallAPI(Request objRequest)
        {
            BaseResponse objResponse = null;

            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(_url);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = _httpMethod;
            string oauthHeader = _oauth.GenerateAuthzHeader(_url, _httpMethod, _releam);

            string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(objRequest);
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, oauthHeader);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();

            }

            string response = string.Empty;
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                response = streamReader.ReadToEnd();
            }
            objResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<BaseResponse>(response);
            return objResponse;
        }


        public static TrackResponse TrackOrder(Request objRequest)
        {
            TrackResponse objResponse = null;
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(_url);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = _httpMethod;
            string oauthHeader = _oauth.GenerateAuthzHeader(_url, _httpMethod, _releam);

            string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(objRequest);
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, oauthHeader);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
            }

            string response = string.Empty;
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                response = streamReader.ReadToEnd();
            }
            objResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<TrackResponse>(response);
            return objResponse;
        }


        public static BaseResponse ActivateOrder(activateOrderRequest objRequest)
        {
            BaseResponse objResponse = null;
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(_url);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = _httpMethod;
            string oauthHeader = _oauth.GenerateAuthzHeader(_url, _httpMethod, _releam);

            string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(objRequest);
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, oauthHeader);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
            }

            string response = string.Empty;
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                response = streamReader.ReadToEnd();
            }
            objResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<BaseResponse>(response);
            return objResponse;
        }



    }
}

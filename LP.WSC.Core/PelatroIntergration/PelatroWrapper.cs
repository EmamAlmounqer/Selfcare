using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using RestSharp;
using RestSharp.Serialization.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.PelatroIntergration
{
    public class PelatroWrapper
    {
        private static string _MvivabaseUrl = string.Empty;
        private static string _channel_name = string.Empty;
        private static string COUNTRY_CODE = string.Empty;
        private static bool EnableTestNumber = false;
        private static bool EnableLogs = false;
        private static string TestNumber = string.Empty;

        static PelatroWrapper()
        {
            _MvivabaseUrl = ConfigurationManager.AppSettings["MvivabaseUrl"];
            _channel_name = ConfigurationManager.AppSettings["channel_name"];
            COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
            EnableTestNumber = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableTestNumber"] ?? "false");
            EnableLogs = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableLogs"] ?? "false");
            TestNumber = ConfigurationManager.AppSettings["TestNumber"];
        }

        public static IRestResponse GetMvivaInAppOffers(string MSISDN, string _offerCategory, string APPlanguage)
        {

            try
            {
                // 1. Validate and format MSISDN
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                if (EnableTestNumber)
                    MSISDN = TestNumber;

                // 2. Prepare API request
                var client = new RestClient(_MvivabaseUrl);
                var request = new RestRequest("Pelatro/MvivaInAppOffers", Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(new
                {
                    owner = MSISDN,
                    channel_name = _channel_name,
                    offerCategory = _offerCategory,
                    language = GetLanguageName(APPlanguage)

                });
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                // 3. Execute request
                var response = client.Execute(request);

                if (!response.IsSuccessful)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaInAppOffers", "ErrorCode: " + response.StatusCode + " message: " + response.ErrorMessage);
                    return null;
                }
                else if(EnableLogs)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaInAppOffers", response.Content);
                }
                return response;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC GetMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                return null;
            }

        }

        static string GetLanguageName(string code)
        {
            switch (code)
            {
                case "en":
                    return "English";
                case "ar":
                    return "Arabic";
                case "hi":
                    return "Hindi";
                case "bn":
                    return "Bengali";
                default:
                    return "English";
            }
        }
    }
}

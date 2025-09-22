using Genesyslab.Processing;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using Mandrill.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Serialization.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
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
        private static string TimeOutValue = string.Empty;

        static PelatroWrapper()
        {
            _MvivabaseUrl = ConfigurationManager.AppSettings["MvivabaseUrl"];
            _channel_name = ConfigurationManager.AppSettings["channel_name"];
            COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
            EnableTestNumber = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableTestNumber"] ?? "false");
            EnableLogs = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableLogs"] ?? "false");
            TestNumber = ConfigurationManager.AppSettings["TestNumber"];
            TimeOutValue = ConfigurationManager.AppSettings["TimeOutValue"] ?? "3000";
        }

        public static IRestResponse GetMvivaInAppOffers(string MSISDN, string _offerCategory, string APPlanguage, out int ResponseCode)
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
                ResponseCode = 0;
                // 2. Prepare API request
                var client = new RestClient(_MvivabaseUrl);
                client.Timeout = Convert.ToInt32(TimeOutValue); // 30 seconds (in milliseconds)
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
                    ResponseCode = -1;
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaInAppOffers", "ErrorCode: " + response.StatusCode + " message: " + response.ErrorMessage);
                    return null;
                }
                if (EnableLogs)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaInAppOffers", response.Content);
                }
                return response;
            }
            catch (TaskCanceledException ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC GetMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                ResponseCode = -2;
                return null;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC GetMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                ResponseCode = -3;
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

        public string FilterMVIVAOffers(string MvivaInAppOffers, string SeviceIds)
        {

            try
            {

                string json = MvivaInAppOffers; // complete JSON here

                // Define the target planIdEventId values
                var targetPlanIds = SeviceIds;

                // Parse the JSON
                var root = JObject.Parse(json);
                var mVivaOffers = root["mVivaOffers"] as JObject;
                var originalOffers = mVivaOffers["offers"] as JArray;

                // Filter offers while keeping the full structure
                var filteredOffers = new JArray();
                foreach (var offer in originalOffers)
                {
                    var primaryMessages = offer["channels"]?["primaryMessage"] as JArray;
                    if (primaryMessages == null) continue;

                    bool hasMatch = false;
                    foreach (var message in primaryMessages)
                    {
                        var planIdEventId = message["message"]?["planIdEventId"]?.ToString();
                        if (planIdEventId != null)
                        {
                            var lstplanIdEventId = planIdEventId.ToStringList();
                            var lstSeviceIds = SeviceIds.ToStringList();
                            if (lstSeviceIds.All(x => lstplanIdEventId.Contains(x)))
                            {
                                hasMatch = true;
                                break; // No need to check other messages for this offer
                            }
                        }
                    }

                    if (hasMatch)
                    {
                        // Add the complete offer object
                        filteredOffers.Add(offer.DeepClone());
                    }
                }

                // Create the filtered result with all original fields
                var filteredResult = new JObject
                {
                    ["mVivaOffers"] = new JObject
                    {
                        ["lookbackPeriodInDays"] = mVivaOffers["lookbackPeriodInDays"],
                        ["offers"] = filteredOffers,
                        ["msisdn"] = mVivaOffers["msisdn"]
                    }
                };

                return filteredResult.ToString();
            }
            catch (Exception ex)
            {

                return "";
            }
        }


        public string MappPromotions(string PelatroJSON)
        {
            if (string.IsNullOrWhiteSpace(PelatroJSON)) return "";
            PelatroJSON = PelatroJSON.Replace('\u201C', '"').Replace('\u201D', '"'); 
            var source = JsonConvert.DeserializeObject<BonusItem>(PelatroJSON);
            var target = new TargetJson
            {
                ID = 0,
                Type = source.icon?.ToUpper() ?? string.Empty,
                Unit = source.unit.ToUpper() ?? string.Empty,
                Value = !string.IsNullOrEmpty(source.value) ? Convert.ToDouble(source.value) : 0,
                text = source.text?.ToUpper() ?? string.Empty,
                Duration = ExtractDays(source.validity),
                timeSegment = !string.IsNullOrEmpty(source.timeSegment) ? source.timeSegment : "All",
                Commitment = 0,
                PromotionDuration = Convert.ToInt16(ExtractDays(source.validity)),
                AlreadyUsed = false,
                AlreadyStarted = false,
                Worth = 0.0,
                IsOptional = false,
                IsSelected = false,
                GroupName = null,
                WalletTopupTriggerValue = 0.0,
                IsDouble = false,
                WalletTopupTriggerValueV2 = 0.0,
                PromotionClass = null,
                ExtensionPeriodInDays = 0,
                SelectedPackages = null,
                DiscountAmount = 0.0,
                IsCVM = false,
                IsStandAlone = false,
                IsMetrics = false,
                ExpiryDate = null,
                Social = source.social ?? new List<string>(),
                flags = source.flags ?? new List<string>(),
            };
            return JsonConvert.SerializeObject(target, Formatting.None);
        }

        private static double ExtractDays(string validity)
        {
            if (string.IsNullOrEmpty(validity)) return 0;
            foreach (var part in validity.Split(' '))
            {
                int number;
                if (int.TryParse(part, out number))
                    return number;
            }
            return 0;
        }
    }
}

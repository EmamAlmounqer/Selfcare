using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetLookUps;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.GetLookUps.API
{
    public class GetLookUps
    {
        private static int eventiddeliverycancelfee = Convert.ToInt32(ConfigurationManager.AppSettings["NobillEventNumber_DeliveryCancelFee"]);
        private static int eventidnumberchangefee = Convert.ToInt32(ConfigurationManager.AppSettings["NobillEventId_NumberChangeFee"]);
        private static int NumberOfCancelDeliveryWithoutFee = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberOfCancelDeliveryWithoutFee"] ?? "5");
        private static int NumberOfChangeNumberWithoutFee = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberOfChangeNumberWithoutFee"] ?? "10");

        public List<GetCountry> GetCountry(out bool Result)
        {
            List<Core.ExternalProductAPIs.Country> Countries = new List<Core.ExternalProductAPIs.Country>();

            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                
                Countries = client.GetCountries(null,null);
                GetCountry result = new GetCountry();
                List<GetCountry> Countrydata = new List<GetCountry>();

                List<string> iso3List = Countries.Select(x => x.CountryCodeISO3.ToLower()).ToList();
                List<CountryTranslation> CountryTranslations = new List<CountryTranslation>();
                using (ContentManagementEntities db = new ContentManagementEntities())
                {
                    CountryTranslations = db.CountryDictionaries.Where(x => iso3List.Contains(x.CountryList.CountryISO3.ToLower()))
                        .Select(a => new CountryTranslation
                        {
                            ISO3 = a.CountryList.CountryISO3.ToLower(),
                            Language = a.SystemLanguage.LanguageCode.ToLower(),
                            Name = a.LocalizedName
                        }).ToList();
                }
                foreach (var item in Countries)
                {
                    result = new GetCountry()
                    {
                        CountryCode = "+" + item.DialCode,
                        CountryName = item.Name,
                        ISO_2Code = item.CountryCodeISO2,
                        ISO_3Code = item.CountryCodeISO3,
                        ZoneIDs = item.ZoneIds,
                        PAYGRatesCalls = 15,
                        PAYGRatesSMS = 10,
                        RoamingRatesCalls = 25,
                        RoamingRatesSMS = 20,
                        Translations = CountryTranslations.Where(x => x.ISO3 == item.CountryCodeISO3.ToLower()).Select(a => new { a.Name, a.Language }).ToArray<object>()
                    };
                    Countrydata.Add(result);
                }

                Result = true;
                return Countrydata;
            }
        }

        public string GetChangeNumberFees(int regID, out bool Result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int ChangeNumberLog = db.ChangeNumberLog.Where(x => x.RegId == regID).Count();
                if (ChangeNumberLog > NumberOfChangeNumberWithoutFee)
                {
                    Result = true;
                    return GetEventPaymentDetails(eventidnumberchangefee);
                }
                else
                {
                    Result = true;
                    return "0";
                }
            }
        }

        public string GetDeliveryCancellationFees(int regID, out bool Result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int deliveryrequest = db.DeliveryRequest.Where(x => x.CustomerCancelationTime != null && x.RegID == regID && x.RequestStatus == 4 && (x.CustomerCancelationReason != "SimActivated" || x.CustomerCancelationReason != "exception occurred" || x.CustomerCancelationReason != "NotOperatingInThisArea" || x.CustomerCancelationReason != "CanNotGetETA" || x.CustomerCancelationReason != "CouriersWillTakesAlongTime" || x.CustomerCancelationReason != "CouriersIsDisabled" || x.CustomerCancelationReason != "NoAvaiableCars")).Count();
                if (deliveryrequest >= NumberOfCancelDeliveryWithoutFee)
                {
                    Result = true;
                    return GetEventPaymentDetails(eventiddeliverycancelfee);
                }
                else
                {
                    Result = true;
                    return "0";
                }
            }
        }

        public GetCurrentDateTimeResponse GetCurrentDateTime()
        {
            return new GetCurrentDateTimeResponse() { LocalDateTime = DateTime.Now.ToWSCFormat(true), UTCDateTime = DateTime.Now.ToWSCFormat() };
        }

        private string GetEventPaymentDetails(int eventId)
        {
            ResultCode resultCode;
            using (POPlanServices client = new POPlanServices())
            {
                EventCharging eventCharging = client.GetEventChargingDetails(eventId, out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    if (eventCharging != null && eventCharging.Price > 0)
                    {
                        return eventCharging.Price.ToString();
                    }
                    else
                    {
                        return "0";
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetLookUps-GetEventPaymentDetails", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message);
                    return "0";
                }
            }
        }

        public List<GetZones> GetZones(string zoneIds, out bool Result)
        {
            List<Core.ExternalProductAPIs.Zone> zones = new List<Core.ExternalProductAPIs.Zone>();
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {

                zones = client.GetZones(null, null);
                if (string.IsNullOrEmpty(zoneIds))
                {
                    zoneIds = "2"; // GCC

                }

                if (!string.IsNullOrEmpty(zoneIds))
                {
                    List<int> zoneIds_Int = zoneIds.Split(',').Select(p => int.Parse(p)).ToList();
                    List<Core.ExternalProductAPIs.Zone> FilterZonesIds = zones.Where(p => zoneIds_Int.Contains(p.Id)).ToList();
                    zones = FilterZonesIds;
                }
                GetZones result = new GetZones();
                List<GetZones> Zonesdata = new List<GetZones>();
                if (zones != null || zones.Count <= 0)
                {
                    foreach (var item in zones)
                    {
                        result = new GetZones()
                        {
                            ID = item.Id,
                            Name = item.Name,
                            Key = item.Key,
                            CountryCodes = item.Countries.Select(x => x.CountryCodeISO3).ToList()
                        };
                        Zonesdata.Add(result);
                    }
                }

                Result = true;
                return Zonesdata;
            }
        }
    }

}
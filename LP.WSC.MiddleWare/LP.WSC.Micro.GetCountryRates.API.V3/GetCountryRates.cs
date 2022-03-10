using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetCountryRates;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Linq;
using System.Runtime.Caching;

namespace LP.WSC.Micro.GetCountryRates.API.V3
{
    public class GetCountryRates
    {
        /// <summary>
        /// Get Country Rates
        /// </summary>
        /// <param name="iso3">ex: JOR</param>
        /// <param name="code"></param>
        /// <returns></returns>
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private string PlanType = ConfigurationManager.AppSettings.Get("PlanType");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string CURRENCY = System.Configuration.ConfigurationManager.AppSettings["CURRENCY"];

        public GetCountriesRatesResponse _GetCountiesRates(string isoCodes, out int code)
        {
            int regId = 0;
            GetCountriesRatesResponse GetCountryRatesResponseobj = new GetCountriesRatesResponse();
            GetCountryRatesResponseobj.CountriesRates = new List<GetCountryRatesResponse>();
            var PreferedCarriersRating = new CarrierRating();
            var OutgoingCallRates = new Outgoingcallrates();
            var otheroperators = new CarrierRating();
            var OtherCarriers = new List<string>();
            var PreferedCarriers = new List<string>();
            //List<Service> AvailableService = null;
            if (!string.IsNullOrEmpty(isoCodes))
            {
                isoCodes = isoCodes.ToUpper();
            }

            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {

                GetCountryRatesResponseobj.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                code = 0;
                return GetCountryRatesResponseobj;
            }
            List<Core.ExternalProductAPIs.Country> CountriesWithOperators = null;
            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;
                CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, out resultCode);
                // AvailableService = client.GetServices(new ServiceRequest { /*ProductCode = DefaultProduct,*/ ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RoamingPAYG, eServiceChargingType.InternationalPAYG } }, out resultCode);
            }

            var outgoingintlCountries = CountriesWithOperators.ToList();

            if (!string.IsNullOrWhiteSpace(isoCodes))
            {
                var _isoCodes = isoCodes.Split(',').ToList();
                outgoingintlCountries = CountriesWithOperators.Where(x => isoCodes.Contains(x.CountryCodeISO3)).ToList();

            }

            if (outgoingintlCountries != null && outgoingintlCountries.Count > 0)
            {
                //---------------------------------------------------------------------------------------------------
                List<string> iso3List = outgoingintlCountries.Select(x => x.CountryCodeISO3.ToLower()).ToList();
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
                List<Core.ExternalProductAPIs.PAYGRate> AvailableService = new List<Core.ExternalProductAPIs.PAYGRate>();
                //---------------------------------------------------------------------------------------------------
                foreach (var outgoingintlCountry in outgoingintlCountries)
                {
                    AvailableService = outgoingintlCountry.PAYGRates;
                    var OutgoingintlCallPricing = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_INT) ?? null;
                    var OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_INT) ?? null;
                    var OutgoingintlSMSPriceOffPeak = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_INT_OFF_PEAK) ?? null;
                    var OutgoingintlCallsPriceOffPeak = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_INT_OFF_PEAK) ?? null;


                    var OutgoingintlCallsPriceOffPeak = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_INT_OFF_PEAK) ?? null;
                    var OutgoingintlSMSPriceOffPeak = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_INT_OFF_PEAK) ?? null;
                    if (OutgoingintlCallPricing != null)
                    {
                        OutgoingCallRates = new Outgoingcallrates
                        {
                            CallsPrice = new Price
                            {
                                Amount = (float)OutgoingintlCallPricing?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(OutgoingintlCallPricing?.Unit)
                            }
                        };
                    }
                    else
                    {
                        OutgoingCallRates = new Outgoingcallrates
                        {
                            CallsPrice = new Price
                            {
                            }
                        };
                    }
                    if (OutgoingintlSmsPricing == null)
                    {
                        OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_INT) ?? null;
                    }
                    if (OutgoingintlSmsPricing != null)
                    {
                        OutgoingCallRates.SMSPrice = new Price
                        {
                            Amount = (float)OutgoingintlSmsPricing?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(eMeasurementUnit.SMSs)
                        };
                    }
                    else
                    {
                        OutgoingCallRates.SMSPrice = new Price();

                    }

                    if (OutgoingintlSMSPriceOffPeak != null)
                    {
                        OutgoingCallRates.SMSPriceOffPeak = new Price
                        {
                            Amount = (float)OutgoingintlSMSPriceOffPeak?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(eMeasurementUnit.SMSs)
                        };
                    }
                    else
                    {
                        OutgoingCallRates.SMSPriceOffPeak = new Price();

                    }
                    if (OutgoingintlCallsPriceOffPeak != null)
                    {
                        OutgoingCallRates.CallsPriceOffPeak = new Price
                        {
                            Amount = (float)OutgoingintlCallsPriceOffPeak?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(OutgoingintlCallsPriceOffPeak?.Unit)
                        };
                    }
                    else
                    {
                        OutgoingCallRates.CallsPriceOffPeak = new Price();

                    }
                    
                   

                    if (OutgoingintlSMSPriceOffPeak != null)
                    {

                        OutgoingCallRates.SMSPriceOffPeak = new Price
                        {
                            Amount = (float)OutgoingintlSMSPriceOffPeak?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(eMeasurementUnit.SMSs)
                        };

                    }
                    else
                    {

                        OutgoingCallRates.SMSPriceOffPeak = new Price
                        {
                        };

                    }

                    if (OutgoingintlCallsPriceOffPeak != null)
                    {

                        OutgoingCallRates.CallsPriceOffPeak = new Price
                        {
                            Amount = (float)OutgoingintlCallsPriceOffPeak?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(OutgoingintlCallsPriceOffPeak?.Unit)
                        };

                    }
                    else
                    {

                        OutgoingCallRates.CallsPriceOffPeak = new Price
                        {
                        };

                    }

                    //if (outgoingintlCountries == null || outgoingintlCountries.Operators == null)
                    //{
                    //    code = -1;
                    //    return GetCountryRatesResponseobj;
                    //}
                    // var firstOperator = outgoingintlCountry.Operators.FirstOrDefault();
                    //if (firstOperator != null)
                    //{
                    PreferedCarriers = outgoingintlCountry.Operators.Select(x => x.Name).Distinct().ToList();
                    var CallbacktoUAE = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM_HOME) ?? null/*?? new Core.ExternalProductAPIs.PAYGRate { }*/; //((int)roamingratetype.CallbacktoUAE).ToString());
                    var Callinsidevisitedcountry = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM_LOCAL) ?? null/*?? new Core.ExternalProductAPIs.PAYGRate { }*/;  //AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Callinsidevisitedcountry).ToString());
                    var Calltoanothercountry = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM_INT) ?? null /*?? new Core.ExternalProductAPIs.PAYGRate { }*/; //AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Calltoanothercountry).ToString());
                    var Inboundcalls = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_IN_ROM) ?? null /*?? new Core.ExternalProductAPIs.PAYGRate { }*/;   /*AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Inboundcalls).ToString())*/;
                    Core.ExternalProductAPIs.PAYGRate ReceivingSMS = null; /*AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.ReceivingSMS).ToString());*/
                    var SendingSMS = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_ROM) ?? null  /*?? new Core.ExternalProductAPIs.PAYGRate { }*/;  /*AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.SendingSMS).ToString());*/
                    if (CallbacktoUAE != null)
                    {
                        PreferedCarriersRating = new CarrierRating();

                        if (CallbacktoUAE != null)
                        {
                            PreferedCarriersRating.BackToHomePrice = new Price
                            {
                                Amount = (float)CallbacktoUAE?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(CallbacktoUAE?.Unit)
                            };
                        }
                        else
                        {
                            PreferedCarriersRating.BackToHomePrice = null;
                        }
                        if (Inboundcalls != null)
                        {
                            PreferedCarriersRating.CallReceivingPrice = new Price
                            {
                                Amount = (float)Inboundcalls?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(Inboundcalls?.Unit)
                            };
                        }
                        else
                        {
                            PreferedCarriersRating.CallReceivingPrice = null;
                        }
                        if (Callinsidevisitedcountry != null)
                        {
                            PreferedCarriersRating.InsideCountryPrice = new Price
                            {
                                Amount = (float)Callinsidevisitedcountry?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(Callinsidevisitedcountry?.Unit)
                            };
                        }
                        else
                        {
                            PreferedCarriersRating.InsideCountryPrice = null;
                        }



                        if (ReceivingSMS != null)
                        {
                            PreferedCarriersRating.SMSReceivingPrice = new Price
                            {
                                Amount = (float)ReceivingSMS?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(ReceivingSMS?.Unit)
                            };
                        }
                        else
                        {
                            PreferedCarriersRating.SMSReceivingPrice = null;
                        }
                        if (SendingSMS != null)
                        {
                            PreferedCarriersRating.SMSSendingPrice = new Price
                            {
                                Amount = (float)SendingSMS?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(SendingSMS?.Unit)
                            };
                        }
                        if (Calltoanothercountry != null)
                            PreferedCarriersRating.ToAnotherCountryPrice = new Price
                            {
                                Amount = (float)Calltoanothercountry?.Rate,
                                Currency = CURRENCY,
                                Unit = GetUnit(Calltoanothercountry?.Unit)
                            };
                        else
                        {
                            PreferedCarriersRating.ToAnotherCountryPrice = null;
                        }
                    }
                    GetCountryRatesResponse CountiesRates1 = new GetCountryRatesResponse
                    {
                        OutgoingCallRates = OutgoingCallRates,
                        RoamingCallsRates = new Roamingcallsrates
                        {
                            OtherCarriers = OtherCarriers,
                            OtherCarriersRating = otheroperators,
                            PreferedCarriers = PreferedCarriers,
                            PreferedCarriersRating = PreferedCarriersRating
                        },
                        CountryCode = outgoingintlCountry.CountryCodeISO3,
                        CountryCodeISO2 = outgoingintlCountry.CountryCodeISO2,
                        DialCode = outgoingintlCountry.DialCode,
                        CountryName = outgoingintlCountry.Name,

                        IsIncludedInInterPacks = outgoingintlCountries != null ? outgoingintlCountry.IncludeInInternationalPack : false,
                        Translations = CountryTranslations.Where(x => x.ISO3 == outgoingintlCountry.CountryCodeISO3.ToLower()).Select(a => new { a.Name, a.Language }).ToArray<object>()
                    };
                    GetCountryRatesResponseobj.CountriesRates.Add(CountiesRates1);
                };
                //if (outgoingintlCountries != null)
                //{
                //    GetCountryRatesResponseobj.CountryCode = outgoingintlCountry.CountryCodeISO3;
                //    GetCountryRatesResponseobj.IsIncludedInInterPacks = outgoingintlCountry.IncludeInInternationalPack;
                //}
                //else
                //{
                //    GetCountryRatesResponseobj.CountryCode = outgoingintlCountry.CountryCodeISO3;
                //}
            }
            code = 0;

            return GetCountryRatesResponseobj;
        }

        private string GetUnit(eMeasurementUnit? unit)
        {
            if (unit == eMeasurementUnit.Minutes)
                return "min";
            if (unit == eMeasurementUnit.MilliSeconds)
                return "min";
            if (unit == eMeasurementUnit.SMSs)
                return "sms";
            return unit?.ToString().ToLower();
        }

        private string GetUnit(LP.WSC.Core.ExternalProductAPIs.eMeasurementUnit? unit)
        {
            if (unit == LP.WSC.Core.ExternalProductAPIs.eMeasurementUnit.Minutes)
                return "min";
            if (unit == LP.WSC.Core.ExternalProductAPIs.eMeasurementUnit.MilliSeconds)
                return "min";
            if (unit == LP.WSC.Core.ExternalProductAPIs.eMeasurementUnit.SMSs)
                return "sms";
            return unit?.ToString().ToLower();
        }

        #region Caching
        /// <summary>
        /// Utilities
        /// </summary>
        /// <param name="data"></param>
        public bool SetCache(object data, out Int32 cacheTimestamp)
        {
            ObjectCache cache = MemoryCache.Default;

            CacheItemPolicy policy = new CacheItemPolicy();
            cacheTimestamp = Convert.ToInt32((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
            try
            {
                var _data = (GetCountriesRatesResponse)data;
                var _cache = new Dictionary<string, CacheModel>();
                var duplicate = new List<GetCountryRatesResponse>();
                //add the object to the cache
                if (_data != null)
                {
                    cacheTimestamp = Convert.ToInt32((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);

                    foreach (var item in _data.CountriesRates)
                    {
                        var _cachedData = new CacheModel() { CacheTimestamp = cacheTimestamp, GetCountryRatesResponse = item };
                        if (_cache.ContainsKey(item.CountryCode))
                        {
                            duplicate.Add(item);
                            duplicate.Add(_cache.Values.FirstOrDefault(k => k.GetCountryRatesResponse.CountryCode == item.CountryCode).GetCountryRatesResponse);
                        }

                        _cache[item.CountryCode] = _cachedData;
                        //_cache.Add(item.CountryCode, _cachedData);

                    }
                }

                cache.Remove("Countries");

                cache.Add("Countries", _cache, policy);

                return true;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return false;
            }
        }

        /// <summary>
        /// GetCache
        /// </summary>
        /// <param name="Key"></param>
        public GetCountriesRatesResponse GetCache(string iso3, out Int32 timestamp, string Key = "Countries")
        {
            var _Result = new GetCountriesRatesResponse();
            _Result.CountriesRates = new List<GetCountryRatesResponse>();
            timestamp = 0;
            try
            {
                //Get the default MemoryCache
                ObjectCache cache = MemoryCache.Default;

                Dictionary<string, CacheModel> cachedValues = (Dictionary<string, CacheModel>)cache.Get(Key);
                if (cachedValues != null && cachedValues.Count > 0)
                {
                    timestamp = cachedValues.Values.FirstOrDefault().CacheTimestamp;
                    if (!string.IsNullOrWhiteSpace(iso3))
                    {
                        _Result.CountriesRates.Add(cachedValues.Values.Where(k => k.GetCountryRatesResponse.CountryCode == iso3.ToUpper()).FirstOrDefault().GetCountryRatesResponse);
                    }
                    else
                    {
                        foreach (var value in cachedValues)
                        {
                            _Result.CountriesRates.Add(value.Value.GetCountryRatesResponse);
                        }
                    }

                    return _Result;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
            }
            timestamp = Convert.ToInt32((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
            return _Result;
        }
        #endregion
    }
}
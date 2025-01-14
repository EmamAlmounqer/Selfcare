using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetCountryRates;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.GetCountryRates.API.V2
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
        public GetCountryRatesResponse _GetCountryRates(string iso3, out int code)
        {
            var GetCountryRatesResponseobj = new GetCountryRatesResponse();
            var PreferedCarriersRating = new CarrierRating();
            var OutgoingCallRates = new Outgoingcallrates();
            var otheroperators = new CarrierRating();
            var OtherCarriers = new List<string>();
            var PreferedCarriers = new List<string>();

            if (!string.IsNullOrEmpty(iso3))
            {
                iso3 = iso3.ToUpper();
            }
            else
            {
                code = -1;
                return new GetCountryRatesResponse();
            }
            List<Core.ExternalProductAPIs.Country> CountriesWithOperators = null;
            List<Core.ExternalProductAPIs.PAYGRate> AvailableService = null;
            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;
                int? productCode = null;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    using (WSCEntities db = new WSCEntities())
                    {
                        productCode = int.Parse(db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ProductCode);

                    }
                }
                CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,productCode, out resultCode);
                //AvailableService = CountriesWithOperators.Select(x => x.PAYGRates).ToList();
            }
            var OutgoingintlCountry = CountriesWithOperators.FirstOrDefault(x => x.CountryCodeISO3 == iso3);
            if (OutgoingintlCountry != null)
            {
                AvailableService = OutgoingintlCountry.PAYGRates;
                var OutgoingintlCallPricing = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_INT) ?? new Core.ExternalProductAPIs.PAYGRate();
                var OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_INT) ?? new Core.ExternalProductAPIs.PAYGRate();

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
                if (OutgoingintlSmsPricing == null)
                {
                    OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_INT) ?? new Core.ExternalProductAPIs.PAYGRate();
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
                OutgoingCallRates.CallsPriceOffPeak = new Price
                {
                    Amount = 0.109f,
                    Currency = "",
                    Unit = "min"
                };
                OutgoingCallRates.SMSPriceOffPeak = new Price
                {
                    Amount = 0.053f,
                    Currency = CURRENCY,
                    Unit = "sms"
                };
            }
            if (OutgoingintlCountry == null || OutgoingintlCountry.Operators == null)
            {
                code = -1;
                return GetCountryRatesResponseobj;
            }
            var firstOperator = OutgoingintlCountry.Operators.FirstOrDefault();
            if (firstOperator != null)
            {
                PreferedCarriers = OutgoingintlCountry.Operators.Select(x => x.Name).Distinct().ToList();
                var CallbacktoUAE = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM_HOME) ?? new Core.ExternalProductAPIs.PAYGRate();//((int)roamingratetype.CallbacktoUAE).ToString());
                var Callinsidevisitedcountry = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM_LOCAL) ?? new Core.ExternalProductAPIs.PAYGRate(); //AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Callinsidevisitedcountry).ToString());
                var Calltoanothercountry = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM_INT) ?? new Core.ExternalProductAPIs.PAYGRate(); //AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Calltoanothercountry).ToString());
                var Inboundcalls = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.VOICE_IN_ROM) ?? new Core.ExternalProductAPIs.PAYGRate(); /*AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Inboundcalls).ToString())*/;
                var ReceivingSMS = new Core.ExternalProductAPIs.PAYGRate(); /*AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.ReceivingSMS).ToString());*/
                var SendingSMS = AvailableService.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.ExternalProductAPIs.eServiceType.SMS_ROM) ?? new Core.ExternalProductAPIs.PAYGRate(); /*AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.SendingSMS).ToString());*/
                if (CallbacktoUAE != null)
                {
                    PreferedCarriersRating = new CarrierRating
                    {
                        BackToHomePrice = new Price
                        {
                            Amount = (float)CallbacktoUAE?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(CallbacktoUAE?.Unit)
                        },
                        CallReceivingPrice = new Price
                        {
                            Amount = (float)Inboundcalls?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(Inboundcalls?.Unit)
                        },
                        InsideCountryPrice = new Price
                        {
                            Amount = (float)Callinsidevisitedcountry?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(Callinsidevisitedcountry?.Unit)
                        },
                        SMSReceivingPrice = new Price
                        {
                            Amount = (float)ReceivingSMS?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(ReceivingSMS?.Unit)
                        },
                        SMSSendingPrice = new Price
                        {
                            Amount = (float)SendingSMS?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(SendingSMS?.Unit)
                        },
                        ToAnotherCountryPrice = new Price
                        {
                            Amount = (float)Calltoanothercountry?.Rate,
                            Currency = CURRENCY,
                            Unit = GetUnit(Calltoanothercountry?.Unit)
                        },
                    };
                }
            }
            GetCountryRatesResponseobj = new GetCountryRatesResponse
            {

                OutgoingCallRates = OutgoingCallRates,

                RoamingCallsRates = new Roamingcallsrates
                {
                    OtherCarriers = OtherCarriers,
                    OtherCarriersRating = otheroperators,
                    PreferedCarriers = PreferedCarriers,
                    PreferedCarriersRating = PreferedCarriersRating
                },
            };
            if (OutgoingintlCountry != null)
            {
                GetCountryRatesResponseobj.CountryCode = OutgoingintlCountry.CountryCodeISO3;
                GetCountryRatesResponseobj.CountryCodeISO2 = OutgoingintlCountry.CountryCodeISO2;
                GetCountryRatesResponseobj.DialCode = OutgoingintlCountry.DialCode;
                GetCountryRatesResponseobj.CountryName = OutgoingintlCountry.Name;
                GetCountryRatesResponseobj.IsIncludedInInterPacks = OutgoingintlCountry.IncludeInInternationalPack;
            }
            else
            {
                GetCountryRatesResponseobj.CountryCode = OutgoingintlCountry.CountryCodeISO3;
                using (ContentManagementEntities db = new ContentManagementEntities())
                {
                    GetCountryRatesResponseobj.Translations = db.CountryDictionaries.Where(x => x.CountryList.CountryISO3.ToLower() == OutgoingintlCountry.CountryCodeISO3.ToLower())
                        .Select(a => new { Name = a.LocalizedName, Language = a.SystemLanguage.LanguageCode.ToLower() }).ToArray<object>();
                }
            }
            code = 0;
            return GetCountryRatesResponseobj;
        }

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
                int? productCode = null;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    using (WSCEntities db = new WSCEntities())
                    {
                        productCode = int.Parse(db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ProductCode);

                    }
                }
                CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,productCode, out resultCode);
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

        /// <summary>
        ///  Get all Countries
        /// </summary>
        /// <param name="lang"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<includeCountry> GetCountries(string lang, out ResponseCode responseCode)
        {
            List<includeCountry> includecountry = new List<includeCountry>();
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<Core.ExternalProductAPIs.Country> allCountries = null;
                    using (POPlanServices client = new POPlanServices())
                    {
                        ResultCode resultCode;
                        int? productCode = null;
                        if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                        {
                            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                            productCode = int.Parse(db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ProductCode);

                            
                        }

                        allCountries = client.GetCountries(lang,productCode, out resultCode);
                    }
                    var iso3 = allCountries.Where(x => x.IncludeInInternationalPack == true).ToList();
                    foreach (var item in iso3)
                    {
                        includecountry.Add(new includeCountry
                        {
                            CountryCode = "+" + item.DialCode,
                            CountryName = item.Name,
                            ISO_2Code = item.CountryCodeISO2,
                            ISO_3Code = item.CountryCodeISO3
                        });
                    }
                    responseCode = ResponseCode.Success;
                    return includecountry;
                }
            }
            catch (Exception ex)
            {
                responseCode = ResponseCode.FAILED;
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG-GetInternationalPlanCountries", "ex: " + ex);
                return includecountry;
            }
        }

        public GetSearchHistoryResponse SearchHistory(string Process, out int code)
        {
            int regId = 0;
            List<CustomerSearchedCountries> UserSearchedIsoCodes = new List<CustomerSearchedCountries>();
            GetSearchHistoryResponse GetSearchHistoryResponseobj = new GetSearchHistoryResponse();
            GetSearchHistoryResponseobj.CountriesRates = new List<GetCountryHistoryRatesResponse>();
            var PreferedCarriersRating = new CarrierRating();
            var OutgoingCallRates = new Outgoingcallrates();
            var otheroperators = new CarrierRating();
            var OtherCarriers = new List<string>();
            var PreferedCarriers = new List<string>();
            List<Service> AvailableService = null;
            //string country = "CAN,JOR";

            //if (!string.IsNullOrEmpty(country))
            //{
            //    country = country.ToUpper();
            //}
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {

                GetSearchHistoryResponseobj.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                code = 0;
                return GetSearchHistoryResponseobj;
            }
            using (WSCEntities context = new WSCEntities())
            {
                UserSearchedIsoCodes = context.CustomerSearchedCountries.Where(x => x.RegId == regId && x.process == Process.ToLower()).ToList();

            }
            if (UserSearchedIsoCodes == null)
            {
                GetSearchHistoryResponseobj.CountriesRates = new List<GetCountryHistoryRatesResponse>();
                code = 0;
                return GetSearchHistoryResponseobj;
            }



            List<Core.ExternalProductAPIs.Country> CountriesWithOperators = null;
            using (POPlanServices client = new POPlanServices())
            {

                ResultCode resultCode;
                var productCode = "";
                using (WSCEntities db = new WSCEntities())
                {
                    productCode = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1).ProductCode;

                }
                CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,int.Parse(productCode), out resultCode);
                AvailableService = client.GetServices(new ServiceRequest { ProductCode = DefaultProduct, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RoamingPAYG } }, out resultCode);

            }

            var outgoingintlCountries = CountriesWithOperators.ToList();


            //var _isoCodes = country.Split(',').ToList();
            outgoingintlCountries = CountriesWithOperators.Where(x => UserSearchedIsoCodes.Select(y => y.isoCodes).Contains(x.CountryCodeISO3)).ToList();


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
                //---------------------------------------------------------------------------------------------------
                foreach (var outgoingintlCountry in outgoingintlCountries)
                {
                    var OutgoingintlCallPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.VOICE_OUT_ROM && outgoingintlCountry.ZoneIds.Any(z => x.ZoneIds.Contains(z)));
                    var OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.SMS_ROM && x.RoamingRateType == ((int)eRomingState.Sending_SMS).ToString() && outgoingintlCountry.ZoneIds.Any(z => x.ZoneIds.Contains(z)));

                    if (OutgoingintlCallPricing != null)
                    {
                        OutgoingCallRates = new Outgoingcallrates
                        {
                            CallsPrice = new Price
                            {
                                Amount = (float)OutgoingintlCallPricing?.Cost,
                                Currency = OutgoingintlCallPricing?.Currency,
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
                        OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.SMS_INT);
                    }
                    if (OutgoingintlSmsPricing != null)
                    {
                        OutgoingCallRates.SMSPrice = new Price
                        {
                            Amount = (float)OutgoingintlSmsPricing?.Cost,
                            Currency = OutgoingintlSmsPricing?.Currency,
                            Unit = GetUnit(OutgoingintlSmsPricing?.Unit)
                        };
                    }
                    else
                    {
                        OutgoingCallRates.SMSPrice = new Price();
                    }

                    //if (outgoingintlCountries == null || outgoingintlCountries.Operators == null)
                    //{
                    //    code = -1;
                    //    return GetCountryRatesResponseobj;
                    //}
                    var firstOperator = outgoingintlCountry.Operators.FirstOrDefault();
                    if (firstOperator != null)
                    {
                        PreferedCarriers = outgoingintlCountry.Operators.Select(x => x.Name).Distinct().ToList();
                        var CallbacktoUAE = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.CallbacktoUAE).ToString());
                        var Callinsidevisitedcountry = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Callinsidevisitedcountry).ToString());
                        var Calltoanothercountry = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Calltoanothercountry).ToString());
                        var Inboundcalls = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Inboundcalls).ToString());
                        var ReceivingSMS = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.ReceivingSMS).ToString());
                        var SendingSMS = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.SendingSMS).ToString());

                        if (CallbacktoUAE != null)
                        {
                            PreferedCarriersRating = new CarrierRating();

                            if (CallbacktoUAE != null)
                            {
                                PreferedCarriersRating.BackToHomePrice = new Price
                                {
                                    Amount = (float)CallbacktoUAE?.Cost,
                                    Currency = CallbacktoUAE.Currency,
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
                                    Amount = (float)Inboundcalls?.Cost,
                                    Currency = Inboundcalls.Currency,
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
                                    Amount = (float)Callinsidevisitedcountry?.Cost,
                                    Currency = Callinsidevisitedcountry.Currency,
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
                                    Amount = (float)ReceivingSMS?.Cost,
                                    Currency = ReceivingSMS.Currency,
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
                                    Amount = (float)SendingSMS?.Cost,
                                    Currency = SendingSMS.Currency,
                                    Unit = GetUnit(SendingSMS?.Unit)
                                };
                            }
                            if (Calltoanothercountry != null)
                                PreferedCarriersRating.ToAnotherCountryPrice = new Price
                                {
                                    Amount = (float)Calltoanothercountry?.Cost,
                                    Currency = Calltoanothercountry.Currency,
                                    Unit = GetUnit(Calltoanothercountry?.Unit)
                                };
                            else
                            {
                                PreferedCarriersRating.ToAnotherCountryPrice = null;
                            }
                        }
                    }

                    GetCountryHistoryRatesResponse CountiesRates1 = new GetCountryHistoryRatesResponse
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
                    GetSearchHistoryResponseobj.CountriesRates.Add(CountiesRates1);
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
            return GetSearchHistoryResponseobj;
        }

        public AvailableInternationalPack GetPreDefinedPlans(string process, string ProductCode, out string responseCode)
        {
            Core.ExternalProductAPIs.ExternalProductAPIsClient clientExternal = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
            List<Core.ExternalProductAPIs.Zone> zones = new List<Core.ExternalProductAPIs.Zone>();
            InternationalPlan RomaingPlanobj = new InternationalPlan();
            List<InternationalPlan> ListRomaingPlanobj = new List<InternationalPlan>();
            List<Service> AvailableService = null;
            ResultCode resultCode;
            AvailableInternationalPack response = new AvailableInternationalPack();
            List<InternationalPack> RoamingPackList = new List<InternationalPack>();
            InternationalPack RoamingPack = new InternationalPack();
            List<PredefinedPlan> PredefinedPlanList = new List<PredefinedPlan>();
            Regions regionsObj = new Regions();
            List<InternationalPLan> RoamingPLans = new List<InternationalPLan>();
            InternationalPLan RoamingPLan = new InternationalPLan();
            List<int> ZoneIds = new List<int>();
            int _PackageTypeID = 0;

            if (process != null)
            {
                if (process.ToLower() == "roaming") _PackageTypeID = (int)PackageTypeID.Roming;
                else _PackageTypeID = (int)PackageTypeID.International;

            }
            else
            {
                response.InternationalPackages = RoamingPackList;
                responseCode = "000";
                return response;
            }
            using (POPlanServices planServicesclient = new POPlanServices())
            {
                PredefinedPlanList = planServicesclient.GetPredefinedPlans(new ServiceRequest { PackageTypeID = _PackageTypeID, ProductCode = Convert.ToInt32(ProductCode) }, out resultCode);
                int? productCode = null;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    using (WSCEntities db = new WSCEntities())
                    {
                        productCode = int.Parse(db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ProductCode);

                    }
                }
                zones = clientExternal.GetZones(null,productCode);

                if (PredefinedPlanList != null)
                {

                    foreach (var PredefinedPlan in PredefinedPlanList)
                    {
                        foreach (var Service in PredefinedPlan.ServiceList)
                        {
                            RoamingPLan = new InternationalPLan
                            {
                                ID = Service.Id,
                                Name = Service.Name,
                                ChargingType = Service.ChargingType.ToString(),
                                Price = Service.Cost,
                                Type = Service.ServiceType.ToString().Replace("_", "-"),
                                Unit = Service.Unit.ToString(),
                                Validity = Service.DurationInDays.ToString(),
                                ZoneIDs = Service.ZoneIds.Distinct().ToList(),
                                VATPercentage = Service.VATPercentage,
                                PriceVATExc = Service.CostVATExc,
                                Value = Service.InitialValue,

                            };

                            ZoneIds.AddRange(Service.ZoneIds);
                            RoamingPLans.Add(RoamingPLan);
                        }
                        List<int> DZoneIds = ZoneIds.Distinct().ToList();
                        RoamingPack = new InternationalPack
                        {
                            Code = PredefinedPlan.PredefinedPlanNameEn,
                            Validity = string.Empty,
                            ValidityInDays = Convert.ToDecimal(PredefinedPlan.ServiceList.FirstOrDefault().AccurateDurationInDays),
                            Price = PredefinedPlan.PlanPrice.NetCost,
                            ZonesIDs = DZoneIds,
                            Countries = zones.Where(x => DZoneIds.Contains(x.Id)).SelectMany(z => z.Countries).Select(z => z.CountryCodeISO3).Distinct().ToList(),
                            Services = RoamingPLans

                        };
                        RoamingPackList.Add(RoamingPack);
                        ZoneIds = new List<int>();
                        RoamingPLans = new List<InternationalPLan>();
                    }
                    response.InternationalPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                else
                {

                    response.InternationalPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                response.InternationalPackages = RoamingPackList;
                responseCode = "000";
                return response;
            }
        }

        public AvailableInternationalPack GetAvailablePlans(string process, string ProductCode, string CountryCode, out string responseCode)
        {
            int regId = 0;
            Core.ExternalProductAPIs.ExternalProductAPIsClient clientExternal = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
            List<Core.ExternalProductAPIs.Zone> zones = new List<Core.ExternalProductAPIs.Zone>();
            InternationalPlan RomaingPlanobj = new InternationalPlan();
            List<InternationalPlan> ListRomaingPlanobj = new List<InternationalPlan>();
            List<Service> AvailableService = null;
            ResultCode resultCode;
            AvailableInternationalPack response = new AvailableInternationalPack();
            List<InternationalPack> RoamingPackList = new List<InternationalPack>();
            InternationalPack RoamingPack = new InternationalPack();
            List<PredefinedPlan> availablePlans = new List<PredefinedPlan>();
            Regions regionsObj = new Regions();
            List<InternationalPLan> RoamingPLans = new List<InternationalPLan>();
            InternationalPLan RoamingPLan = new InternationalPLan();
            List<int> ZoneIds = new List<int>();
            //var  ZoneSByCountyCode ;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {

                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                responseCode = "000";
                return response;
            }
            int _PackageTypeID = 0;
            if (process != null)
            {
                if (process.ToLower() == "roaming") _PackageTypeID = (int)PackageTypeID.Roming;
                else _PackageTypeID = (int)PackageTypeID.International;

            }
            else
            {
                response.InternationalPackages = RoamingPackList;
                responseCode = "000";
                return response;
            }
            using (POPlanServices AvailablePlansclient = new POPlanServices())
            {
                availablePlans = AvailablePlansclient.GetPredefinedPlans(new ServiceRequest { PackageTypeID = _PackageTypeID, ProductCode = Convert.ToInt32(ProductCode) }, out resultCode);
                int? productCode = null;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    using (WSCEntities db = new WSCEntities())
                    {
                        productCode = int.Parse(db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1).ProductCode);

                    }
                }
                zones = clientExternal.GetZones(null, productCode);
                var zoneIDsOfCountry = zones.Where(z => z.Countries.Any(y => y.CountryCodeISO3 == CountryCode)).Select(z => z.Id).ToList();
                availablePlans = availablePlans.Where(p => p.ServiceList.Any(m => zoneIDsOfCountry.Any(z => m.ZoneIds.Contains(z)))).ToList();
                if (availablePlans != null)
                {

                    foreach (var AvailablePlan in availablePlans)
                    {
                        foreach (var Service in AvailablePlan.ServiceList)
                        {
                            RoamingPLan = new InternationalPLan
                            {
                                ID = Service.Id,
                                Name = Service.Name,
                                ChargingType = Service.ChargingType.ToString(),
                                Price = Service.Cost,
                                Type = Service.ServiceType.ToString().Replace("_", "-"),
                                Unit = Service.Unit.ToString(),
                                Validity = Service.DurationInDays.ToString(),
                                ZoneIDs = Service.ZoneIds.Distinct().ToList(),
                                VATPercentage = Service.VATPercentage,
                                PriceVATExc = Service.CostVATExc,
                                Value = Service.InitialValue,

                            };
                            ZoneIds.AddRange(Service.ZoneIds);
                            RoamingPLans.Add(RoamingPLan);
                        }
                        RoamingPack = new InternationalPack
                        {
                            Code = AvailablePlan.PredefinedPlanNameEn,
                            Validity = AvailablePlan.Validity.ToWSCFormat(),
                            ValidityInDays = Convert.ToDecimal(AvailablePlan.ServiceList.FirstOrDefault().AccurateDurationInDays),
                            Price = AvailablePlan.PlanPrice.NetCost,
                            ZonesIDs = ZoneIds.Distinct().ToList(),
                            Countries = zones.Where(x => ZoneIds.Contains(x.Id)).SelectMany(z => z.Countries).Select(z => z.CountryCodeISO3).Distinct().ToList(),
                            Services = RoamingPLans

                        };
                        RoamingPackList.Add(RoamingPack);
                        ZoneIds = new List<int>();
                        RoamingPLans = new List<InternationalPLan>();
                    }
                    //Save Search History Five Countery Code For The User History 
                    WSCEntities Context = new WSCEntities();
                    var checkIfUserHasThisSearchBefore = Context.CustomerSearchedCountries.FirstOrDefault(x => x.RegId == regId && x.isoCodes == CountryCode && x.process == process);
                    if (checkIfUserHasThisSearchBefore == null)
                    {
                        CustomerSearchedCountries UserHistory = new CustomerSearchedCountries();
                        UserHistory.RegId = regId;
                        UserHistory.isoCodes = CountryCode;
                        UserHistory.process = process;
                        Context.CustomerSearchedCountries.Add(UserHistory);
                        Context.SaveChanges();
                    }
                    response.InternationalPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                else
                {

                    response.InternationalPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                response.InternationalPackages = RoamingPackList;
                responseCode = "000";
                return response;
            }
        }

        public SubscripeInternationalResponse subscription(string packCode, string CountryCode, string MSISDN, out string responseCode)
        {
            List<int> PlanID = new List<int>();
            //PlanID = PlanID.Distinct().ToList();
            //PlanID = PlanID.Where(p => p != -1 && p != 0).ToList();
            ResultCode resultCode;
            List<PredefinedPlan> PredefinedPlanList = new List<PredefinedPlan>();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SubscripeInternationalResponse Results = new SubscripeInternationalResponse();
            string PrimaryMSISDN = null;
            if (MSISDN == null)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    PrimaryMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber;
                    if (PrimaryMSISDN == null)
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        responseCode = "-2";
                        return Results;
                    }
                }

                MSISDN = PrimaryMSISDN;
            }



            List<int> PakegIds = new List<int>() { (int)PackageTypeID.Roming, (int)PackageTypeID.International };

            using (POPlanServices subscriptionclient = new POPlanServices())
            {
                PredefinedPlanList = subscriptionclient.GetPredefinedPlans(new ServiceRequest { PackageTypeIDs = PakegIds, ProductCode = subscriptionclient.GetProductCodeByMSISDN(regId, MSISDN) }, out resultCode);
                PredefinedPlan _predefinedPlan = PredefinedPlanList.FirstOrDefault(x => x.PredefinedPlanNameEn == packCode);
                PlanID = _predefinedPlan.ServiceList.Select(x => x.Id).ToList();

                List<PaymentHistory> subscription = subscriptionclient.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { ProductCode = subscriptionclient.GetProductCodeByMSISDN(regId, MSISDN), MSISDN = MSISDN }, ProcessAction = eProcessAction.DirectSubscribe, ServiceIds = PlanID, SkipSpendLimit = false, paymentMethod = Core.POPlanServices.ePaymentMethod.Wallet, CountryCode = CountryCode ?? null }, out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    responseCode = "000";
                    return Results;
                }
                else
                {

                    if (resultCode.ErrorCode == "004")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.InCorrectServiceIDs].Result;

                    }
                    else if (resultCode.ErrorCode == "008")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.CustomerPlanStatusIncorrect].Result;
                    }
                    else if (resultCode.ErrorCode == "009")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.CustomerPlanNotPaid].Result;

                    }
                    else if (resultCode.ErrorCode == "017")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;

                    }
                    else if (resultCode.ErrorCode == "001")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSubscription].Result;

                    }
                    else if (resultCode.ErrorCode == "016")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.PlanAlreadyStopped].Result;

                    }
                    else if (resultCode.ErrorCode == "014")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;

                    }
                    else if (resultCode.ErrorCode == "015")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;

                    }
                    else if (resultCode.ErrorCode == "069")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;

                    }
                    else if (resultCode.ErrorCode == "002")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;

                    }
                    else if (resultCode.ErrorCode == "018")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoActiveSubscriptions].Result;

                    }
                    else if (resultCode.ErrorCode == "019")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;

                    }
                    else if (resultCode.ErrorCode == "020")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;

                    }
                    else if (resultCode.ErrorCode == "061" || resultCode.ErrorCode == "067" || resultCode.ErrorCode == "072" || resultCode.ErrorCode == "101")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                    }
                    else if (resultCode.ErrorCode == "062")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                    }
                    else if (resultCode.ErrorCode == "084")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully].Result;
                    }
                    else if (resultCode.ErrorCode == "085")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.AfterSaleActionIsNotAllowedSincePaymentInProgress].Result;
                    }
                    else if (resultCode.ErrorCode == "086")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    }
                    else if (resultCode.ErrorCode == "177")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.CustomerhasreachedhislimitfortheinternationalPlan].Result;
                    }
                    else if (resultCode.ErrorCode == "098")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.ThisCountryincludedinyourpurchasedRoamingbundle].Result;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.ErrorCode + ",MessageDetails=" + resultCode.ErrorCode);
                    //return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    responseCode = "-1";
                    return Results;
                }

            }

        }

        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
    }
}
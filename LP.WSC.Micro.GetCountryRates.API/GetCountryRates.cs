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

namespace LP.WSC.Micro.GetCountryRates.API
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

        public GetCountryRatesResponse _GetCountryRates(string iso3, out int code)
        {
            var GetCountryRatesResponseobj = new GetCountryRatesResponse();
            var PreferedCarriersRating = new CarrierRating();
            var OutgoingCallRates = new Outgoingcallrates();
            var otheroperators = new CarrierRating();
            var OtherCarriers = new List<string>();
            var PreferedCarriers = new List<string>();
            List<Service> AvailableService = null;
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
                AvailableService = client.GetServices(new ServiceRequest { ProductCode = DefaultProduct, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RoamingPAYG } }, out resultCode);
            }
            var OutgoingintlCountry = CountriesWithOperators.FirstOrDefault(x => x.CountryCodeISO3 == iso3);
            if (OutgoingintlCountry != null)
            {
                var OutgoingintlCallPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.VOICE_OUT_ROM && OutgoingintlCountry.ZoneIds.Any(z => x.ZoneIds.Contains(z)));
                var OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.SMS_ROM && x.RoamingRateType == "5" && OutgoingintlCountry.ZoneIds.Any(z => x.ZoneIds.Contains(z)));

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
                var CallbacktoUAE = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.CallbacktoUAE).ToString());
                var Callinsidevisitedcountry = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Callinsidevisitedcountry).ToString());
                var Calltoanothercountry = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Calltoanothercountry).ToString());
                var Inboundcalls = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.Inboundcalls).ToString());
                var ReceivingSMS = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.ReceivingSMS).ToString());
                var SendingSMS = AvailableService.FirstOrDefault(x => x.ZoneIds.Contains(firstOperator.ZoneId) && x.RoamingRateType == ((int)roamingratetype.SendingSMS).ToString());
                if (CallbacktoUAE != null)
                {
                    PreferedCarriersRating = new CarrierRating
                    {
                        BackToHomePrice = new Price
                        {
                            Amount = (float)CallbacktoUAE?.Cost,
                            Currency = CallbacktoUAE?.Currency,
                            Unit = GetUnit(CallbacktoUAE?.Unit)
                        },
                        CallReceivingPrice = new Price
                        {
                            Amount = (float)Inboundcalls?.Cost,
                            Currency = Inboundcalls?.Currency,
                            Unit = GetUnit(Inboundcalls?.Unit)
                        },
                        InsideCountryPrice = new Price
                        {
                            Amount = (float)Callinsidevisitedcountry?.Cost,
                            Currency = Callinsidevisitedcountry?.Currency,
                            Unit = GetUnit(Callinsidevisitedcountry?.Unit)
                        },
                        SMSReceivingPrice = new Price
                        {
                            Amount = (float)ReceivingSMS?.Cost,
                            Currency = ReceivingSMS?.Currency,
                            Unit = GetUnit(ReceivingSMS?.Unit)
                        },
                        SMSSendingPrice = new Price
                        {
                            Amount = (float)SendingSMS?.Cost,
                            Currency = SendingSMS?.Currency,
                            Unit = GetUnit(SendingSMS?.Unit)
                        },
                        ToAnotherCountryPrice = new Price
                        {
                            Amount = (float)Calltoanothercountry?.Cost,
                            Currency = Calltoanothercountry?.Currency,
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
            GetCountriesRatesResponse GetCountryRatesResponseobj = new GetCountriesRatesResponse();
            GetCountryRatesResponseobj.CountriesRates = new List<GetCountryRatesResponse>();
            var PreferedCarriersRating = new CarrierRating();
            var OutgoingCallRates = new Outgoingcallrates();
            var otheroperators = new CarrierRating();
            var OtherCarriers = new List<string>();
            var PreferedCarriers = new List<string>();
            List<Service> AvailableService = null;
            if (!string.IsNullOrEmpty(isoCodes))
            {
                isoCodes = isoCodes.ToUpper();
            }
            //else
            //{
            //    code = -1;
            //    return new GetCountiesRatesResponse();
            //}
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
                        var bookedNumber=db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (bookedNumber != null) {
                            productCode = int.Parse(bookedNumber.ProductCode);
                        }

                    }
                }
                
                CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,productCode, out resultCode);
                AvailableService = client.GetServices(new ServiceRequest { ProductCode = DefaultProduct, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RoamingPAYG } }, out resultCode);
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
                            float? cost = null;
                            PreferedCarriersRating = new CarrierRating
                            {
                                BackToHomePrice = new Price
                                {
                                    Amount = CallbacktoUAE!=null?(float)CallbacktoUAE?.Cost: cost,
                                    Currency = CallbacktoUAE?.Currency,
                                    Unit = GetUnit(CallbacktoUAE?.Unit)
                                },
                                CallReceivingPrice = new Price
                                {
                                    Amount = Inboundcalls!=null?(float)Inboundcalls?.Cost:cost,
                                    Currency = Inboundcalls?.Currency,
                                    Unit = GetUnit(Inboundcalls?.Unit)
                                },
                                InsideCountryPrice = new Price
                                {
                                    Amount = Callinsidevisitedcountry != null ? (float)Callinsidevisitedcountry?.Cost:cost,
                                    Currency = Callinsidevisitedcountry?.Currency,
                                    Unit = GetUnit(Callinsidevisitedcountry?.Unit)
                                },
                                SMSReceivingPrice = new Price
                                {
                                    Amount = ReceivingSMS != null ? (float)ReceivingSMS?.Cost:cost,
                                    Currency = ReceivingSMS?.Currency,
                                    Unit = GetUnit(ReceivingSMS?.Unit)
                                },
                                SMSSendingPrice = new Price
                                {
                                    Amount = SendingSMS != null ? (float)SendingSMS?.Cost:cost,
                                    Currency = SendingSMS?.Currency,
                                    Unit = GetUnit(SendingSMS?.Unit)
                                },
                                ToAnotherCountryPrice = new Price
                                {
                                    Amount = Calltoanothercountry != null ? (float)Calltoanothercountry?.Cost:cost,
                                    Currency = Calltoanothercountry?.Currency,
                                    Unit = GetUnit(Calltoanothercountry?.Unit)
                                },
                            };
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
            if (unit == eMeasurementUnit.SMSs)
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

        public GetSearchHistoryResponse SearchHistory(string Process,  out int code)
        {
            GetSearchHistoryResponse GetSearchHistoryResponseobj = new GetSearchHistoryResponse();
            GetSearchHistoryResponseobj.CountriesRates = new List<GetCountryHistoryRatesResponse>();
            var PreferedCarriersRating = new CarrierRating();
            var OutgoingCallRates = new Outgoingcallrates();
            var otheroperators = new CarrierRating();
            var OtherCarriers = new List<string>();
            var PreferedCarriers = new List<string>();
            List<Service> AvailableService = null;
            string country = "CAN,JOR";
            if (!string.IsNullOrEmpty(country))
            {
                country = country.ToUpper();
            }
            //else
            //{
            //    code = -1;
            //    return new GetCountiesRatesResponse();
            //}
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
                AvailableService = client.GetServices(new ServiceRequest { ProductCode = DefaultProduct, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RoamingPAYG } }, out resultCode);
            }

            var outgoingintlCountries = CountriesWithOperators.ToList();

            if (!string.IsNullOrWhiteSpace(country))
            {
                var _isoCodes = country.Split(',').ToList();
                outgoingintlCountries = CountriesWithOperators.Where(x => country.Contains(x.CountryCodeISO3)).ToList();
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
                            PreferedCarriersRating = new CarrierRating
                            {
                                BackToHomePrice = new Price
                                {
                                    Amount = (float)CallbacktoUAE?.Cost,
                                    Currency = CallbacktoUAE?.Currency,
                                    Unit = GetUnit(CallbacktoUAE?.Unit)
                                },
                                CallReceivingPrice = new Price
                                {
                                    Amount = (float)Inboundcalls?.Cost,
                                    Currency = Inboundcalls?.Currency,
                                    Unit = GetUnit(Inboundcalls?.Unit)
                                },
                                InsideCountryPrice = new Price
                                {
                                    Amount = (float)Callinsidevisitedcountry?.Cost,
                                    Currency = Callinsidevisitedcountry?.Currency,
                                    Unit = GetUnit(Callinsidevisitedcountry?.Unit)
                                },
                                SMSReceivingPrice = new Price
                                {
                                    Amount = (float)ReceivingSMS?.Cost,
                                    Currency = ReceivingSMS?.Currency,
                                    Unit = GetUnit(ReceivingSMS?.Unit)
                                },
                                SMSSendingPrice = new Price
                                {
                                    Amount = (float)SendingSMS?.Cost,
                                    Currency = SendingSMS?.Currency,
                                    Unit = GetUnit(SendingSMS?.Unit)
                                },
                                ToAnotherCountryPrice = new Price
                                {
                                    Amount = (float)Calltoanothercountry?.Cost,
                                    Currency = Calltoanothercountry?.Currency,
                                    Unit = GetUnit(Calltoanothercountry?.Unit)
                                },
                            };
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
    }
}
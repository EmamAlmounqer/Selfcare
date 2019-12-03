using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetCountryRates;

using System.Configuration;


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
                    CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, out resultCode);
                    AvailableService = client.GetServices(new ServiceRequest { ProductCode = DefaultProduct, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.PAYG } }, out resultCode);
                }
                var OutgoingintlCountry = CountriesWithOperators.FirstOrDefault(x => x.CountryCodeISO3 == iso3);
                if (OutgoingintlCountry != null)
                {
                    var OutgoingintlCallPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.VOICE_INT && x.ZoneId == OutgoingintlCountry.ZoneId);
                    var OutgoingintlSmsPricing = AvailableService.FirstOrDefault(x => x.ServiceType == eServiceType.SMS_INT && x.ZoneId == OutgoingintlCountry.ZoneId);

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
                    var CallbacktoUAE = AvailableService.FirstOrDefault(x => x.ZoneId == firstOperator.ZoneId && x.RoamingRateType == ((int)roamingratetype.CallbacktoUAE).ToString());
                    var Callinsidevisitedcountry = AvailableService.FirstOrDefault(x => x.ZoneId == firstOperator.ZoneId && x.RoamingRateType == ((int)roamingratetype.Callinsidevisitedcountry).ToString());
                    var Calltoanothercountry = AvailableService.FirstOrDefault(x => x.ZoneId == firstOperator.ZoneId && x.RoamingRateType == ((int)roamingratetype.Calltoanothercountry).ToString());
                    var Inboundcalls = AvailableService.FirstOrDefault(x => x.ZoneId == firstOperator.ZoneId && x.RoamingRateType == ((int)roamingratetype.Inboundcalls).ToString());
                    var ReceivingSMS = AvailableService.FirstOrDefault(x => x.ZoneId == firstOperator.ZoneId && x.RoamingRateType == ((int)roamingratetype.ReceivingSMS).ToString());
                    var SendingSMS = AvailableService.FirstOrDefault(x => x.ZoneId == firstOperator.ZoneId && x.RoamingRateType == ((int)roamingratetype.SendingSMS).ToString());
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
                    GetCountryRatesResponseobj.IsIncludedInInterPacks = OutgoingintlCountry.IncludeInInternationalPack;
                }
                else
                {
                    GetCountryRatesResponseobj.CountryCode = OutgoingintlCountry.CountryCodeISO3;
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
                            allCountries = client.GetCountries(lang, out resultCode);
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
        }
    }

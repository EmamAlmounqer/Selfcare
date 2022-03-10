using LP.WSC.Core.CRMIntegration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetCountryRates;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.GetCountryRates
{
    public class GetCountryRates
    {
        private string SMSAmount = ConfigurationManager.AppSettings["SMSAmount"];
        /// <summary>
        /// Get Country Rates
        /// </summary>
        /// <param name="iso3">ex: JOR</param>
        /// <param name="code"></param>
        /// <returns></returns>
        public GetCountryRatesResponse _GetCountryRates(string iso3, out int code)
        {
            LP.WSC.Core.CRMIntegration.OutgoingintlPAYGResponse OutgoingintlPAYG = new Core.CRMIntegration.OutgoingintlPAYGResponse();
            OutgoingintlPAYG = LP.WSC.Core.CRMIntegration.CRMWrapper.OutgoingintlPAYG();

            LP.WSC.Core.CRMIntegration.RoamingintlPAYGResponse RoamingintlPAYG = new Core.CRMIntegration.RoamingintlPAYGResponse();
            RoamingintlPAYG = LP.WSC.Core.CRMIntegration.CRMWrapper.RoamingintlPAYG();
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

            if (OutgoingintlPAYG.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success && RoamingintlPAYG.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
            {

                var OutgoingintlCountry = OutgoingintlPAYG.Data.Countries.FirstOrDefault(x => x.iso3 == iso3);
                var RoamingintlPAYGCountry = RoamingintlPAYG.Data.Countries.FirstOrDefault(x => x.iso3 == iso3);
                if (OutgoingintlCountry != null)
                {
                    var OutgoingintlPricing = OutgoingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == OutgoingintlCountry.zoneid);

                    if (OutgoingintlPricing != null)
                    {
                        OutgoingCallRates = new Outgoingcallrates
                        {
                            CallsPrice = new Price
                            {
                                Amount = OutgoingintlPricing.CallPricing.price,
                                Currency = OutgoingintlPricing.CallPricing.currency,
                                Unit = OutgoingintlPricing.CallPricing.unit
                            },
                            SMSPrice = new Price
                            {
                                Amount = OutgoingintlPricing.SMSPricing.price,
                                Currency = OutgoingintlPricing.SMSPricing.currency,
                                Unit = OutgoingintlPricing.SMSPricing.unit
                            },
                        };
                    }

                }
                if (RoamingintlPAYGCountry != null)
                {
                    if (RoamingintlPAYGCountry?.operators != null)
                    {
                        PreferedCarriers = new List<string>();
                        foreach (var item in RoamingintlPAYGCountry.operators)
                        {
                            var CallbacktoUAE = RoamingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == item.zoneid && x.roamingratetype == (int)roamingratetype.CallbacktoUAE);
                            var Callinsidevisitedcountry = RoamingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == item.zoneid && x.roamingratetype == (int)roamingratetype.Callinsidevisitedcountry);
                            var Calltoanothercountry = RoamingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == item.zoneid && x.roamingratetype == (int)roamingratetype.Calltoanothercountry);
                            var Inboundcalls = RoamingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == item.zoneid && x.roamingratetype == (int)roamingratetype.Inboundcalls);
                            var ReceivingSMS = RoamingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == item.zoneid && x.roamingratetype == (int)roamingratetype.ReceivingSMS);
                            var SendingSMS = RoamingintlPAYG.Data.Pricing.FirstOrDefault(x => x.zoneid == item.zoneid && x.roamingratetype == (int)roamingratetype.SendingSMS);

                            PreferedCarriersRating = new CarrierRating
                            {
                                BackToUAEPrice = new Price
                                {
                                    Amount = CallbacktoUAE.price,
                                    Currency = CallbacktoUAE.currency,
                                    Unit = CallbacktoUAE.unit
                                },
                                CallReceivingPrice = new Price
                                {
                                    Amount = Inboundcalls.price,
                                    Currency = Inboundcalls.currency,
                                    Unit = Inboundcalls.unit
                                },
                                InsideCountryPrice = new Price
                                {
                                    Amount = Callinsidevisitedcountry.price,
                                    Currency = Callinsidevisitedcountry.currency,
                                    Unit = Callinsidevisitedcountry.unit
                                },
                                SMSReceivingPrice = new Price
                                {
                                    Amount = ReceivingSMS.price,
                                    Currency = ReceivingSMS.currency,
                                    Unit = ReceivingSMS.unit
                                },
                                SMSSendingPrice = new Price
                                {
                                    Amount = SendingSMS.price,
                                    Currency = SendingSMS.currency,
                                    Unit = SendingSMS.unit
                                },

                                ToAnotherCountryPrice = new Price
                                {
                                    Amount = Calltoanothercountry.price,
                                    Currency = Calltoanothercountry.currency,
                                    Unit = Calltoanothercountry.unit
                                },

                            };
                            PreferedCarriers.Add(item.name);
                        }

                    }
                }
                else if (RoamingintlPAYGCountry == null && OutgoingintlCountry == null)
                {
                    code = -1;
                    return GetCountryRatesResponseobj;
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
                    GetCountryRatesResponseobj.CountryCode = OutgoingintlCountry.iso3;
                    GetCountryRatesResponseobj.IsIncludedInInterPacks = OutgoingintlCountry.includeininternationalpack;
                }
                else
                {
                    GetCountryRatesResponseobj.CountryCode = RoamingintlPAYGCountry.iso3;
                }
                code = 0;
                return GetCountryRatesResponseobj;
            }
            else
            {
                code = 0;
                return new GetCountryRatesResponse();
            }
        }
        /// <summary>
        /// Get include International Plan Countries
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<string> GetInternationalPlanCountries(out int code)
        {
            List<string> iso3 = new List<string>();
            LP.WSC.Core.CRMIntegration.OutgoingintlPAYGResponse OutgoingintlPAYG = new Core.CRMIntegration.OutgoingintlPAYGResponse();
            OutgoingintlPAYG = LP.WSC.Core.CRMIntegration.CRMWrapper.OutgoingintlPAYG();
            try
            {
                if (OutgoingintlPAYG.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    iso3 = OutgoingintlPAYG.Data.Countries.Where(x => x.includeininternationalpack == true).Select(x => x.iso3).ToList();
                    code = 0;
                    return iso3;
                }
                else
                {
                    code = -1;
                    return iso3;
                }
            }
            catch (Exception ex)
            {
                code = -1;
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG-GetInternationalPlanCountries", "ex: " + ex);
                return iso3;
            }
        }
        /// <summary>
        /// Get all Countries
        /// </summary>
        /// <param name="lang"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<includeCountry> GetCountries(string lang, out int code)
        {
            List<includeCountry> includecountry = new List<includeCountry>();
            LP.WSC.Core.CRMIntegration.OutgoingintlPAYGResponse OutgoingintlPAYG = new Core.CRMIntegration.OutgoingintlPAYGResponse();
            OutgoingintlPAYG = LP.WSC.Core.CRMIntegration.CRMWrapper.OutgoingintlPAYG();
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (OutgoingintlPAYG.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                    {
                        List<string> iso3 = OutgoingintlPAYG.Data.Countries.Where(x => x.includeininternationalpack == true).Select(x => x.iso3).ToList();
                        var Countries = from Country in db.Countries join iso in iso3 on Country.ISO_3 equals iso select new { Country.ArabicDescription, Country.ISO_2, Country.ISO_3, Country.CountryCode, Country.EnglishDescription };
                        if (lang == "ar")
                        {

                            foreach (var item in Countries)
                            {
                                includecountry.Add(new includeCountry
                                {
                                    CountryCode = "+" + item.CountryCode,
                                    CountryName = item.ArabicDescription,
                                    ISO_2Code = item.ISO_2,
                                    ISO_3Code = item.ISO_3
                                });

                            }
                        }
                        else
                        {
                            foreach (var item in Countries)
                            {
                                includecountry.Add(new includeCountry
                                {
                                    CountryCode = "+" + item.CountryCode,
                                    CountryName = item.EnglishDescription,
                                    ISO_2Code = item.ISO_2,
                                    ISO_3Code = item.ISO_3
                                });
                            }
                        }
                        code = 0;
                        return includecountry;
                    }
                    else
                    {
                        code = -1;
                        return includecountry;
                    }
                }
            }
            catch (Exception ex)
            {
                code = -1;
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-OutgoingintlPAYG-GetInternationalPlanCountries", "ex: " + ex);
                return includecountry;
            }
        }
    }
}



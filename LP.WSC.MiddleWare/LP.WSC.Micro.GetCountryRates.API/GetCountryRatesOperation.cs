using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetCountryRates;

namespace LP.WSC.Micro.GetCountryRates.API
{
    public class GetCountryRatesOperation : OperationBase
    {
        public GetCountryRatesResponse GetCountryRates(string iso3)
        {
            GetCountryRatesResponse result = new GetCountryRatesResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            result = GetCountryRatesobj._GetCountryRates(iso3, out code);
            if (code == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else if (code == -1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.InvalidISO3].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return result;
            }
        }

        public GetCountriesRatesResponse GetCountriesRates(string isoCodes)
        {
            GetCountriesRatesResponse result = new GetCountriesRatesResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            result = GetCountryRatesobj._GetCountiesRates(isoCodes, out code);
            if (code == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else if (code == -1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.InvalidISO3].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return result;
            }
        }

        public GetInternationalPlanCountriesResponse GetInternationalPlanCountries(string lang)
        {
            GetInternationalPlanCountriesResponse result = new GetInternationalPlanCountriesResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            ResponseCode responseCode;
            result.Country = GetCountryRatesobj.GetCountries(lang, out responseCode);
            result.Response = (new ValidationMsg())[responseCode].Result;
            return result;
        }

        public GetSearchHistoryResponse SearchHistory(string Process )
        {
            GetSearchHistoryResponse result = new GetSearchHistoryResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            result = GetCountryRatesobj.SearchHistory(Process,   out code);
            if (code == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else if (code == -1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.InvalidISO3].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return result;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetCountryRates;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.GetCountryRates.API.V3
{
    public class GetCountryRatesOperation : OperationBase
    {
        public GetCountriesRatesResponse GetCountriesRates(string isoCodes, out Int32 _cacheTimestamp)
        {
            GetCountriesRatesResponse result = new GetCountriesRatesResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            var _cache = GetCountryRatesobj.GetCache(isoCodes, out _cacheTimestamp);
            var FromDate = new DateTime();
            var _time = HttpClientContext.Get("If-Modified-Since");
            var cacheTimestamp = new DateTime();

            if (!string.IsNullOrWhiteSpace(_time))
            {
                //format of _time is UNIX
                FromDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(_time));
                cacheTimestamp = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(_cacheTimestamp));
            }

            if (_cache == null || _cache.CountriesRates == null || !(_cache.CountriesRates.Count > 0) || FromDate < cacheTimestamp /*|| FromDate== new DateTime()*/)
            {
                result = GetCountryRatesobj._GetCountiesRates("", out code);

                //this because if RegId is empty  _GetCountiesRates wil return code = 0 and empty result.CountriesRates
                bool isCacheable = code == 0 && result != null && result.CountriesRates != null & result.CountriesRates.Count > 0;

                if (isCacheable)
                    GetCountryRatesobj.SetCache(result, out _cacheTimestamp);

                //if isoCodes is specified return just it's list as response not all countries list 
                if (!string.IsNullOrWhiteSpace(isoCodes) && isCacheable)
                {
                    var _temp = new GetCountriesRatesResponse();
                    _temp.CountriesRates = new List<GetCountryRatesResponse>();
                    _temp.CountriesRates.Add(result.CountriesRates.FirstOrDefault(k => k.CountryCode == isoCodes.ToUpper()));
                    result = _temp;
                }
            }
            else if (FromDate < cacheTimestamp || FromDate == new DateTime())
            {
                //send response from cache data
                result = _cache;
                code = 0;
            }
            else
            {
                //send response for user to use device cache 
                code = 1;
            }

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
            else if (code == 1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.UseDeviceCache].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return result;
            }
        }



        public GetCountriesRatesResponse CountriesRatesWithoutZones(string MSISDN, string process)
        {
            GetCountriesRatesResponse result = new GetCountriesRatesResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();

            //GetCountriesRates( null, out Int32 _cacheTimestamp);



            return result;
        }

    }
}
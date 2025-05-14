using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetCountryRates;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.GetCountryRates.API.V4
{
    public class GetCountryRatesOperation : OperationBase
    {
        public GetCountriesRatesv4Response GetCountriesRates(string isoCodes, out Int32 _cacheTimestamp)
        {
            GetCountriesRatesv4Response result = new GetCountriesRatesv4Response();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                _cacheTimestamp = 0;
                return result;
            }
            var productCode = "1";
            using (WSCEntities db = new WSCEntities())
            {
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if(Booked_Numbers!=null) productCode=Booked_Numbers.ProductCode;

            }
            var _cache = GetCountryRatesobj.GetCache(isoCodes, out _cacheTimestamp, $"Countries_{productCode}");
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
                    GetCountryRatesobj.SetCache(result, out _cacheTimestamp, $"Countries_{productCode}");

                //if isoCodes is specified return just it's list as response not all countries list 
                if (!string.IsNullOrWhiteSpace(isoCodes) && isCacheable)
                {
                    var _temp = new GetCountriesRatesv4Response();
                    _temp.CountriesRates = new List<GetCountryRatesV4Response>();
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
        public GetCountriesForZeroRatesResponse GetCountriesForZeroRates(string isoCodes, out Int32 _cacheTimestamp)
        {
            GetCountriesForZeroRatesResponse result = new GetCountriesForZeroRatesResponse();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                _cacheTimestamp = 0;
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            var productCode = "1";
            using (WSCEntities db = new WSCEntities())
            {
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (Booked_Numbers != null) productCode = Booked_Numbers.ProductCode;

            }
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code = 0;
            var _cache = GetCountryRatesobj.GetCacheForZeroRates(isoCodes, out _cacheTimestamp, $"CountriesForZeroRates_{productCode}");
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
                result = GetCountryRatesobj._GetCountiesForZeroRates();

                //this because if RegId is empty  _GetCountiesRates wil return code = 0 and empty result.CountriesRates
                bool isCacheable = result != null && result.CountriesRates != null & result.CountriesRates.Count > 0;

                if (isCacheable)
                    GetCountryRatesobj.SetCacheForZeroRates(result, out _cacheTimestamp, $"CountriesForZeroRates_{productCode}");

                //if isoCodes is specified return just it's list as response not all countries list 
                if (!string.IsNullOrWhiteSpace(isoCodes) && isCacheable)
                {
                    var _temp = new GetCountriesForZeroRatesResponse();
                    _temp.CountriesRates = new List<GetCountryForZeroRatesResponse>();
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

    }
}
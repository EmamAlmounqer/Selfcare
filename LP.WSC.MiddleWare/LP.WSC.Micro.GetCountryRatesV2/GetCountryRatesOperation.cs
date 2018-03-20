using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetCountryRates;

namespace LP.WSC.Micro.GetCountryRatesV2
{
    public class GetCountryRatesOperation : OperationBase
    {
        public GetCountryRatesResponse GetCountryRates(string iso3)
        {
            GetCountryRatesResponse result = new GetCountryRatesResponse();

            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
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
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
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
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetCountryRates;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.GetCountryRates.API.V2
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

        public GetSearchHistoryResponse SearchHistory(string Process)
        {
            GetSearchHistoryResponse result = new GetSearchHistoryResponse();
            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            int code;
            result = GetCountryRatesobj.SearchHistory(Process, out code);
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


        public AvailableInternationalPack PreDefined(string process, string ProductCode)
        {
            AvailableInternationalPack Response = new AvailableInternationalPack();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            //string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
            //if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
            //{
            //    MSISDN = TestPhoneNumber;
            //}

            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            string responseCode = "0";
            Response = GetCountryRatesobj.GetPreDefinedPlans(process, ProductCode, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-1")
                Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            else if (responseCode == "-2")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == "001")
                Response.Response = (new ValidationMsg())[ResponseCode.UnexpectedErrorCRM].Result;
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public AvailableInternationalPack Available(string process, string ProductCode, string CountryCode)
        {
            AvailableInternationalPack Response = new AvailableInternationalPack();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null /*&& ClientContext.Instance["Email"] != null*/)
            {
                //Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            //string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
            //if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
            //{
            //    MSISDN = TestPhoneNumber;
            //}

            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            string responseCode = "0";
            Response = GetCountryRatesobj.GetAvailablePlans(process, ProductCode, CountryCode, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-1")
                Response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            else if (responseCode == "-2")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == "001")
                Response.Response = (new ValidationMsg())[ResponseCode.UnexpectedErrorCRM].Result;
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public SubscripeInternationalResponse subscription(string packCode, string CountryCode/*, string packCode*/, string MSISDN)
        {
            SubscripeInternationalResponse Response = new SubscripeInternationalResponse();

            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);

            //string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
            //if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
            //{
            //    MSISDN = TestPhoneNumber;
            //}

            GetCountryRates GetCountryRatesobj = new GetCountryRates();
            string responseCode = "0";
            Response = GetCountryRatesobj.subscription(packCode, CountryCode, MSISDN, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //else if (responseCode == "014")
            //    Response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
            //else if (responseCode == "-2")
            //    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            //else if (responseCode == "036")
            //    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            //else if (responseCode == "015")
            //    Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            //else if (responseCode == "020")
            //    Response.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
            ////else if (responseCode == "002")
            ////    Response.Response = (new ValidationMsg())[ResponseCode.Invaled].Result;
            //else
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            //}
            return Response;
        }


       
    }
}
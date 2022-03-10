using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetRoamingPlansV2;

namespace LP.WSC.Micro.GetRoamingPlans.API
{
    public class GetRoamingPlansOperation : OperationBase
    {
        public RomaingRatingResponse GetRoamingDataPlans()
        {
            RomaingRatingResponse Response = new RomaingRatingResponse();
            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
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

            GetRoamingPlans getPlansObj = new GetRoamingPlans();
            string responseCode = "0";
            Response = getPlansObj.GetRoamingDataPlans(RegId, out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "001")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.UnexpectedErrorCRM].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN)
        {
            CurrentPlansResponse Response = new CurrentPlansResponse();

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

            GetRoamingPlans getPlansObj = new GetRoamingPlans();
            string responseCode = "0";
            Response = getPlansObj.GetCurrentRoamingDataPlans(MSISDN, regId, out responseCode);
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

        public AvailableRoamingPack PreDefined(string ProductCode)
        {
            AvailableRoamingPack Response = new AvailableRoamingPack();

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

            GetRoamingPlans getPlansObj = new GetRoamingPlans();
            string responseCode = "0";
            Response = getPlansObj.GetPreDefinedPlans(ProductCode, out responseCode);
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

        public AvailableRoamingPack Available(string ProductCode, string CountryCode)
        {
            AvailableRoamingPack Response = new AvailableRoamingPack();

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

            GetRoamingPlans getPlansObj = new GetRoamingPlans();
            string responseCode = "0";
             Response = getPlansObj.GetAvailablePlans(ProductCode, CountryCode, out responseCode);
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

        public SubscripedRoamingPacks Current(string MSISDN)
        {
            SubscripedRoamingPacks Response = new SubscripedRoamingPacks();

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

            GetRoamingPlans getPlansObj = new GetRoamingPlans();
            string responseCode = "0";
            Response = getPlansObj.GetCurrentPlans(MSISDN, out responseCode);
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

        public SubscripeRoamingResponse subscription(string packCode, string CountryCode/*, string packCode*/)
        {
            SubscripeRoamingResponse Response = new SubscripeRoamingResponse();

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

            GetRoamingPlans getPlansObj = new GetRoamingPlans();
            string responseCode = "0";
            Response = getPlansObj.subscription(packCode, CountryCode,  out responseCode);
            if (Response != null && responseCode == "000")
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "014")
                Response.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
            else if (responseCode == "-2")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == "036")
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == "015")
                Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == "020")
                Response.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

    }
}
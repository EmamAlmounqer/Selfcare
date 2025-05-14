using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Customer;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.Customer.API
{
    public class CustomerOperation : OperationBase
    {
        //private static Customer _customerObj;
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        //static CustomerOperation()
        //{
        //    _customerObj = new Customer();
        //}

        public SaveVATDetailsResponse SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber)
        {
            SaveVATDetailsResponse Response = new SaveVATDetailsResponse();
            Customer _customerObj = new Customer();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                _customerObj.SaveVATDetails(companyName, companyAddress, taxRegistrationNumber, regId, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }


        public SaveCustomerProductResponse SaveCustomerProduct(string productCode)
        {

            SaveCustomerProductResponse Response = new SaveCustomerProductResponse();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Customer _customerObj = new Customer();

                _customerObj.SaveCustomerProduct(productCode, regId, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }


        public GetCustomerSavedProductResponse GetCustomerSavedProduct()
        {


            GetCustomerSavedProductResponse Response = new GetCustomerSavedProductResponse();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Customer _customerObj = new Customer();

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.Product = _customerObj.GetCustomerSavedProduct(regId, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public CustomerPromotionsResponse GetCustomerPromotions(string MSISDN)
        {
            Customer _customerObj = new Customer();

            CustomerPromotionsResponse Response = new CustomerPromotionsResponse();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                Response.Promotions = _customerObj.GetCustomerPromotions(MSISDN, regId, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public CustomerNumbersResponseV2 GetCustomerNumbers()
        {
            CustomerNumbersResponseV2 Response = new CustomerNumbersResponseV2();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Customer _customerObj = new Customer();

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.Numbers = _customerObj.GetCustomerNumbers(regId, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }


        public TerminatedAccountMSISDNResponse GetTerminatedAccountMSISDN(string email)
        {
            Customer _customerObj = new Customer();

            TerminatedAccountMSISDNResponse Response = new TerminatedAccountMSISDNResponse();
            Response = _customerObj.GetTerminatedAccountMSISDN(email);
            return Response;
        }

        public ValidateMSISDNResponse ValidateMSISDN(string MSISDN)
        {
            CustomerData customerDataDetails;
            ValidateMSISDNResponse Response = new ValidateMSISDNResponse();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
            if (customerDetails != 0)
            {

                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;

            }
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;




        }

        public SetNumberAvatarResponse SetNumberAvatar(string MSISDN, string AvatarName)
        {
            int regId = 0;
            SetNumberAvatarResponse Response = new SetNumberAvatarResponse();
            using (WSCEntities db = new WSCEntities())
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (regId != 0)
                {
                    var numberDetail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (numberDetail != null)
                    {
                        numberDetail.Avatar = AvatarName;
                        db.SaveChanges();
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Response;

                }
            }
         

        }
    }
}
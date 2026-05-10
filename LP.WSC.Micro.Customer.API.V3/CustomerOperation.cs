using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.TraccarProxy;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Customer;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LP.WSC.Core.NotificationIntegration;

namespace LP.WSC.Micro.Customer.API
{
    public class CustomerOperation : OperationBase
    {
        //private static Customer _customerObj;
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool UpdateNobilLang = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["UpdateNobilLang"]);
        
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
            NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails = new NobillCommunicator.VMNobillAPIs.CustomerData();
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



        public UpdateLangResponse UpdateLang(string Lang, string MSISDN)
        {
            UpdateLangResponse Response = new UpdateLangResponse();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null && ClientContext.Instance["RegId"] != null)
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    using (WSCEntities db = new WSCEntities())
                    {
                        if (!string.IsNullOrEmpty(MSISDN) && !MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers primaryNumber = new Booked_Numbers();
                        if (!string.IsNullOrEmpty(MSISDN))
                            primaryNumber = db.Booked_Numbers.FirstOrDefault(y => y.BookedNumber == MSISDN && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1 && y.RegId== regId);
                        else
                            primaryNumber = db.Booked_Numbers.OrderBy(x => x.ReservationTime).FirstOrDefault(y => y.RegId == regId && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1 && y.IsPrimary == true);

                        
                        primaryNumber.Language = Lang.ToLower();
                        db.SaveChanges();

                        Registration oRegistration = db.Registration.FirstOrDefault(y => y.ID == regId && y.IsActive == true);

                        if (primaryNumber != null)
                        {
                            if (UpdateNobilLang)
                            {
                                if (Lang.ToLower() == "ar")
                                    Task.Run(() => NobillCustomerDetails.ModifySubscription(primaryNumber.BookedNumber, SubscribtionPropertyName.locale, SubscibtionPropertyValue.ar));
                                else
                                    Task.Run(() => NobillCustomerDetails.ModifySubscription(primaryNumber.BookedNumber, SubscribtionPropertyName.locale, SubscibtionPropertyValue.en));
                            }
                            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");

                            Email = primaryNumber.Email;
                            NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                            Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                            {
                                Lang = Lang,//HttpClientContext.Get("Lang"),
                                DeviceId = new List<string>() { deviceId/*(string)HttpClientContext.Get("Virgin-Device-Id")*/ },
                                Email = Email,
                                OperationType = "UPDATELANG",
                                WaitResponse = false


                            }
                              )); if (!string.IsNullOrEmpty(oRegistration.AccountNumber))
                                Task.Run(() => CRMWrapper.UpdateCustomer(new UpdateCustomerRequest() { contactid = oRegistration.CustomerID, LanguagePreference = Lang }));
                            Task.Run(() => CRMWrapper.UpdateCustomer(new UpdateCustomerRequest() { contactid = oRegistration.CustomerID, LanguagePreference = Lang }));

                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("UpdateLang", ex.Message);

                    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }


        public MigrationProductCodeResponse MigrationProductCode(string MSISDN)
        {
            MigrationProductCodeResponse response = new MigrationProductCodeResponse();
            int regId = -1;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    CustomerMigrationDetails details = db.CustomerMigrationDetails.Where(y => y.RegId == regId).OrderByDescending(x => x.ID).FirstOrDefault();
                    if (details != null)
                    {
                        response.PreviousProductCode = details.PreviousProductCode;
                        response.NewProductCode = details.NewProductCode;
                    }
                    else
                    {
                        Booked_Numbers number = db.Booked_Numbers.Where(x => x.RegId == regId && x.BookedNumber == MSISDN).FirstOrDefault();
                        response.PreviousProductCode = number?.ProductCode;
                        response.NewProductCode = number?.ProductCode;
                    }
                }
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public LinesByCustomerIdResponse LinesByCustomerId(string MSISDN)
        {
            LinesByCustomerIdResponse Response = new LinesByCustomerIdResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Customer _customerObj = new Customer();
                Response = _customerObj.LinesByCustomerId(MSISDN);
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Integration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.General;
using LP.WSC.Core.TaxInvoiceSystem;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Micro.DataContract.Customer;
using LP.WSC.Core.CASService;
using LP.WSC.NobillCommunicator;
using System.ServiceModel.Web;
using LP.WSC.Core.POPlanServices;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Configuration;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using RestSharp;

namespace LP.WSC.Micro.Customer.API
{

    public class Customer
    {
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
        private List<string> productcategoryfor5G = (System.Configuration.ConfigurationManager.AppSettings["productcategoryfor5G"]).ToStringList() ?? null;
        //private List<string> TWTEligibleProductsCode = (System.Configuration.ConfigurationManager.AppSettings["TWTEligibleProductsCode"]).ToStringList() ?? null;
        //private string TWTUserNameAndPassword = System.Configuration.ConfigurationManager.AppSettings["TWTUserNameAndPassword"] ?? "";
        //private string TWTeligibilityService = System.Configuration.ConfigurationManager.AppSettings["TWTeligibilityServiceURL"] ?? "";

        public void SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber, int regId, out ResponseCode responseCode)
        {

            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                if (registration != null)
                {
                    string MSISDN = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber;
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        CRMWrapper.UpdateCustomer(new UpdateCustomerRequest { VATDetails = new VATDetails { Address1 = companyAddress, CompanyName = companyName, TRN = taxRegistrationNumber }, contactid = registration.CustomerID });
                        var readCustomerObj = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = registration.CustomerID });
                        TaxInvoiceSystemWrapper.Customer(new Core.TaxInvoiceSystemIntegration.CustomerRequest { Address = companyAddress, CompanyName = companyName, CRMCustomerID = registration.CustomerID, Email = registration.Email, MSISDN = MSISDN, TRN = taxRegistrationNumber, Name = readCustomerObj?.Data?.firstname });
                        responseCode = ResponseCode.Success;
                    }
                    else
                    {
                        responseCode = ResponseCode.PhoneNumberNotFound;
                    }
                }
                else
                {
                    responseCode = ResponseCode.EmailIsNullOrEmpty;
                }
            }

        }

        public List<NumberwithFamilyDetails> GetCustomerNumbers(int regID, out ResponseCode responseCode)
        {

            List<string> numbers = new List<string>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();

            List<NumberwithFamilyDetails> Numbers = new List<NumberwithFamilyDetails>();

            using (WSCEntities db = new WSCEntities())
            {
                string _eSIMUrl = string.Empty;
                // CAS_ServicesIntegration cas_ServicesIntegration = new CAS_ServicesIntegration();
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID && x.IsActive);
                string bookedNumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber;
                List<int> access = db.Access.Where(z => z.RegID == registration.ID && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                if (access != null)
                {
                    var numbersWitheAcces1 = db.Booked_Numbers./*Include("Registration").*/Include("VanityLevels").Where(y => (access.Contains(y.ID) && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1));
                    if (numbersWitheAcces1 != null)
                    {
                        numbersWitheAcces.AddRange(numbersWitheAcces1);
                    }
                }

                List<Booked_Numbers> primaryNumber = db.Booked_Numbers.Include("VanityLevels").Where(y => y.RegId == registration.ID && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1).ToList<Booked_Numbers>();
                if (primaryNumber == null)
                {
                    responseCode = ResponseCode.PhoneNumberNotFound;
                    return Numbers;
                }
                numbersWitheAcces.AddRange(primaryNumber);
                if (registration != null)
                {
                    POPlanServices client = new POPlanServices();
                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
                    //-----------------------Fitch The Esim Details From Database ------------------------------------------
                    List<int> userBookedNumberId = numbersWitheAcces.Select(e => e.ID).ToList();
                    List<ESimDetails> UserEsimDetails = db.ESimDetails.Where(x => userBookedNumberId.Contains(x.BookedNumberID ?? 0)).ToList();

                    foreach (Booked_Numbers number in numbersWitheAcces)
                    {
                        bool IsEsim = UserEsimDetails.Any(x => x.BookedNumberID == number.ID && x.IsESIM == true);
                        if (IsEsim)
                        {
                            using (ActivationService.ActivationServiceClient Activationclient = new ActivationService.ActivationServiceClient())
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                Activationclient.ClientCredentials.UserName.UserName = _activationUsername;
                                Activationclient.ClientCredentials.UserName.Password = _activationPassword;

                                _eSIMUrl = Activationclient.GetSMDPByMSISDN(number.BookedNumber);
                            }
                        }
                        else
                        {
                            _eSIMUrl = string.Empty;
                        }

                        int productId = int.Parse(number.ProductCode);
                        if (productId == 0)
                        {
                            productId = int.Parse(registration.ProductCode);
                        }

                        Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);

                        Registration registrationForAll = db.Registration.FirstOrDefault(x => x.ID == number.RegId && x.IsActive);
                        Access accessForAll = db.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && regID == x.RegID && x.AccessTypeID == 1);

                        NumberwithFamilyDetails numberwithfamilyDetails = new NumberwithFamilyDetails();
                        //numberwithfamilyDetails.RelatedNumber = numbers;
                        numberwithfamilyDetails.MSISDN = number.BookedNumber;
                        numberwithfamilyDetails.PUKCode = ViewPUKcode(number.BookedNumber);
                        numberwithfamilyDetails.eSIMUrl = _eSIMUrl;
                        numberwithfamilyDetails.AvatarName = number.Avatar;
                        numberwithfamilyDetails.Language = number.Language;
                        SubscribtionData subscribtionDetails = null;
                        int result = NobillCustomerDetails.GetSubscribtionData(number.BookedNumber, out subscribtionDetails);
                        if (result == 0)
                        {
                            using (ActivationService.ActivationServiceClient Activationclient = new ActivationService.ActivationServiceClient())
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                Activationclient.ClientCredentials.UserName.UserName = _activationUsername;
                                Activationclient.ClientCredentials.UserName.Password = _activationPassword;
                                string accountNumber = subscribtionDetails.account_number;
                                numberwithfamilyDetails.JoiningDate = Activationclient.GetActivationDateByAccountNo(accountNumber);
                            }
                        }

                        POPlanServices POClient = new POPlanServices();
                        var POMainProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null);
                        var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);

                        if (number.IsMainPlanShare && POFamilyProdact.Any(x => x.ProductCode == Convert.ToInt32(number.ProductCode)) && POMainProdact.Any(x => x.ProductCode == Convert.ToInt32(registration.ProductCode)))
                            numberwithfamilyDetails.IsMainPlanShare = false;
                        else
                            numberwithfamilyDetails.IsMainPlanShare = number.IsMainPlanShare;
                        numberwithfamilyDetails.VanityLevelId = number.VanityLevels.VanityID /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)number.VanityLevelId*/;
                        if (registration.ID == number.RegId)
                        {
                            // get the tage Name from the CustomerAgeRange Table 
                            CustomerAgeRange customerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.MainRegId == regID && x.BookedNumberId == number.ID);
                            if (customerAgeRange != null && customerAgeRange.TagName != null)
                            {
                                numberwithfamilyDetails.Name = customerAgeRange.TagName;
                            }
                            else
                            {


                                numberwithfamilyDetails.Name = number.TagName;
                                if (number.TagName == null)
                                {
                                    bool IFTgeNameForChild = db.Access.Any(x => x.BookedNumberID == number.ID && x.TagName != null && x.AccessTypeID == 1);
                                    if (IFTgeNameForChild)
                                    {
                                        var TgeNameForChild = db.Access.FirstOrDefault(x => x.BookedNumberID == number.ID && x.AccessTypeID == 1).TagName;
                                        numberwithfamilyDetails.Name = TgeNameForChild;
                                    }
                                }
                            }
                        }
                        else
                        {
                            CustomerAgeRange customerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.MainRegId == regID && x.BookedNumberId == number.ID);
                            if (customerAgeRange != null && customerAgeRange.TagName != null)
                            {
                                numberwithfamilyDetails.Name = customerAgeRange.TagName;
                            }
                            else
                            {
                                numberwithfamilyDetails.Name = accessForAll.TagName;
                            }

                        }
                        if (number.SimReplacement != null && number.SimReplacement.IsActivated == false) numberwithfamilyDetails.RunningReplacementOperation = number.SimReplacement.ReplacementOperation;
                        else numberwithfamilyDetails.RunningReplacementOperation = null;
                        numberwithfamilyDetails.Email = registrationForAll.Email;

                        if (number.RegId == regID)
                        {
                            numberwithfamilyDetails.AccessTypeID = 2;
                        }
                        else
                        {

                            numberwithfamilyDetails.AccessTypeID = accessForAll.AccessTypeID;

                        }
                        numberwithfamilyDetails.Language = number.Language;
                        numberwithfamilyDetails.AccessTypeName = Enum.GetName(typeof(eAccessType), numberwithfamilyDetails.AccessTypeID).ToString();
                        numberwithfamilyDetails.IsPrimary = number.IsPrimary;
                        numberwithfamilyDetails.productcategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value;
                        numberwithfamilyDetails.Is5G = numberwithfamilyDetails.productcategory != null ? productcategoryfor5G.Contains(numberwithfamilyDetails.productcategory) ? true : false : false;
                        numberwithfamilyDetails.productCode = Int32.Parse(number.ProductCode);
                        var POiotProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);

                        if (POiotProdact.Any(n => n.ProductCode == Convert.ToInt32(numberwithfamilyDetails.productCode)))
                        {
                            if (number.DeviceIdentifier != null && number.DeviceIdentifier != "")
                            {
                                numberwithfamilyDetails.deviceIdentifier = number.DeviceIdentifier;
                                numberwithfamilyDetails.Token = registrationForAll.TrackingToken;
                            }
                            else
                            {
                                numberwithfamilyDetails.deviceIdentifier = null;
                                numberwithfamilyDetails.Token = null;
                            }
                        }
                        //if (TWTEligibleProductsCode.Contains(number.ProductCode))
                        //    numberwithfamilyDetails.IsEligibleForTWT = GetTWTeligibility(number.BookedNumber);

                        numberwithfamilyDetails.Status = GetStatus(number);
                        Numbers.Add(numberwithfamilyDetails);

                    }

                    responseCode = ResponseCode.Success;
                    return Numbers;

                }
                else
                {
                    responseCode = ResponseCode.EmailNotregistered;
                    return Numbers;
                }

            }


        }

        public int GetStatus(Booked_Numbers booked_numbers)
        {
            int StatusResult = 1;
            string msisdn = booked_numbers.BookedNumber;


            if (booked_numbers.ReservationStatus == (int)ReservationType.initial)
            {
                StatusResult = (int)NumberBookingStatus.Initial;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.commit)
            {
                StatusResult = (int)NumberBookingStatus.Committed;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.cancel)
            {
                StatusResult = (int)NumberBookingStatus.Canceled;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.autoCancel)
            {
                StatusResult = (int)NumberBookingStatus.AutoCanceled;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.MNPInitial)
            {
                StatusResult = (int)NumberBookingStatus.InitialMNP;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
            {
                StatusResult = (int)NumberBookingStatus.InitialNChange;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
            {
                StatusResult = (int)NumberBookingStatus.InitialNChange;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.commitToChangeNumber)
            {
                StatusResult = (int)NumberBookingStatus.CommitNChange;
            }
            if (booked_numbers.BookingStatus == 1)
            {
                StatusResult = (int)NumberBookingStatus.Activated;
            }
            return StatusResult;
        }

        public TerminatedAccountMSISDNResponse GetTerminatedAccountMSISDN(string email)
        {
            TerminatedAccountMSISDNResponse response = new TerminatedAccountMSISDNResponse();
            using (WSCEntities db = new WSCEntities())
            {
                CAS_ServicesIntegration cas_ServicesIntegration = new CAS_ServicesIntegration();
                Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && !x.IsActive);
                if (registration != null)
                {
                    string terminatedNumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.Termination)?.BookedNumber ?? string.Empty;
                    if (!string.IsNullOrEmpty(terminatedNumber))
                    {
                        var customerNumberStatus = cas_ServicesIntegration.GetCustomerNumberStatus(terminatedNumber, registration.CustomerID);
                        if (customerNumberStatus != null)
                        {
                            switch (customerNumberStatus.INNumberStatus)
                            {
                                case INNumberStatus.ActiveWitSameAccount:
                                case INNumberStatus.FrozenWitSameAccount:
                                    response.MSISDN = terminatedNumber;
                                    response.Status = DataContract.Customer.NumberStatus.Owned.ToString();
                                    break;
                                case INNumberStatus.Terminated:
                                    var numberDetails = NumberBookingAPIs.GetNumberDetails(terminatedNumber);
                                    if (numberDetails != null && numberDetails.Code == 0 && numberDetails?.Number?.BookingStatus == 1)
                                    {
                                        response.MSISDN = terminatedNumber;
                                        response.Status = DataContract.Customer.NumberStatus.Available.ToString();
                                    }
                                    else
                                    {
                                        response.MSISDN = terminatedNumber;
                                        response.Status = DataContract.Customer.NumberStatus.NotAvailable.ToString();
                                    }

                                    break;
                                case INNumberStatus.ActivatedWithDifferentAccount:
                                    response.MSISDN = terminatedNumber;
                                    response.Status = DataContract.Customer.NumberStatus.NotAvailable.ToString();
                                    break;
                            }
                            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return response;
                        }
                        else
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.GeneralErrorFromCAS].Result;
                            return response;
                        }
                    }
                    else
                    {
                        response.MSISDN = string.Empty;
                        response.Status = DataContract.Customer.NumberStatus.NotAvailable.ToString();
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return response;
                    }

                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.ThisAccountIsNotTerminated].Result;
                    return response;
                }

            }
        }

        public List<DataContract.Customer.Promotion> GetCustomerPromotions(string MSISDN, int regID, out ResponseCode responseCode)
        {
            List<DataContract.Customer.Promotion> promotions = new List<DataContract.Customer.Promotion>();
            using (WSCEntities db = new WSCEntities())
            {
                ResultCode resultCode;
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID && x.IsActive);
                if (registration != null)
                {
                    string Number = registration.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN)?.BookedNumber ?? MSISDN;
                    if (!string.IsNullOrEmpty(Number))
                    {
                        List<PromotionBenefit> scheduledCustomerPromotion;
                        using (POPlanServices client = new POPlanServices())
                        {
                            scheduledCustomerPromotion = client.GetScheduledCustomerPromotion(Number, out resultCode);
                            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                            {
                                if (scheduledCustomerPromotion != null && scheduledCustomerPromotion?.Count > 0)
                                {
                                    foreach (var item in scheduledCustomerPromotion)
                                    {
                                        if (item.IsAllowed)
                                        {
                                            if (item.PromotionId == (int)DataContract.Customer.PromoDiscountType.MGM)
                                                promotions.Add(new DataContract.Customer.Promotion { Category = item.SchedulingType.ToString(), Description = item.SchedulingType.ToString(), Priority = item.Priority, Type = CustomerPromotionTypes.MGM.ToString(), Value = GetPlanById(item.FreeServiceId)?.InitialValue.ToString() });
                                            else if (item.PromotionId == (int)DataContract.Customer.PromoDiscountType.RecurringData)
                                                promotions.Add(new DataContract.Customer.Promotion { Category = item.SchedulingType.ToString(), Description = item.SchedulingType.ToString(), Priority = item.Priority, Type = CustomerPromotionTypes.RecurringData.ToString(), Value = GetPlanById(item.FreeServiceId)?.InitialValue.ToString() });
                                            else
                                                promotions.Add(new DataContract.Customer.Promotion { Category = item.SchedulingType.ToString(), Description = item.SchedulingType.ToString(), Priority = item.Priority, Type = item.Name, Value = GetPlanById(item.FreeServiceId)?.InitialValue.ToString() });
                                        }
                                    }
                                }
                            }

                        }
                    }
                }
                responseCode = ResponseCode.Success;
                return promotions;

            }
        }

        public void SaveCustomerProduct(string productCode, int regID, out ResponseCode responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID);
                if (registration != null)
                {
                    registration.ProductCode = productCode;
                    db.SaveChanges();
                }
                responseCode = ResponseCode.Success;
            }
        }

        public LP.WSC.Micro.DataContract.Customer.Product GetCustomerSavedProduct(int regID, out ResponseCode responseCode)
        {
            LP.WSC.Micro.DataContract.Customer.Product ProductResult = new LP.WSC.Micro.DataContract.Customer.Product();
            Core.POPlanServices.ResultCode resultCode;
            using (POPlanServices client = new POPlanServices())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID);
                    if (registration != null && registration.ProductCode != null)
                    {
                        Core.ExternalProductAPIs.Product product = client.GetProductByCode(Convert.ToInt32(registration.ProductCode), out resultCode);
                        if (product != null)
                        {
                            ProductResult = new LP.WSC.Micro.DataContract.Customer.Product()
                            {
                                CustomerProfile = product?.INProfile?.CustomerProfile,
                                CurrencyDesc = "SAR",
                                EndDateTime = product?.EndDate.ToWSCFormat(),
                                Name = product.Name,
                                ProductCode = product.ProductCode,
                                ProductId = product.ProductId,
                                StartDateTime = product?.StartDate.ToWSCFormat(),
                                StatusDesc = product.StatusId.ToString(),
                                StatusId = (int)product.StatusId,
                                VanityLevel = product.INProfile.VanityLevel,
                                WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                                ProcessRestriction = product?.ProcessRestriction

                            };
                            //foreach (var item in product.ProductPaymentMethods)
                            //{
                            //    ProductResult.ProductPaymentMethods.Add(new ProductPaymentMethod
                            //    {
                            //        Id = (int)item.PaymentMethodId,
                            //        Name = item.PaymentMethodId.ToString(),
                            //        Priority = item.Priority
                            //    });
                            //}
                        }
                    }
                }
            }
            responseCode = ResponseCode.Success;
            return ProductResult;

        }

        private Service GetPlanById(int id)
        {
            List<Service> lservice;
            Service service = new Service();
            ResultCode resultCode = new ResultCode();
            using (POPlanServices client = new POPlanServices())
            {
                lservice = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { id } }, out resultCode);

                service = lservice.FirstOrDefault();

            }
            return service;
        }

        public string ViewPUKcode(string msisdn)
        {
            string ViewPUKcode = null;
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
            SIMData SIMDataDetails = null;
            int result = -1;
            result = NobillCustomerDetails.GetSimeData(msisdn, out SIMDataDetails);
            if (result == 0)
            {
                ViewPUKcode = SIMDataDetails.puk1;
            }
            return ViewPUKcode;
        }

        //public bool GetTWTeligibility(string msisdn)
        //{
        //    var client = new RestClient(string.Format(TWTeligibilityService, msisdn));
        //    var request = new RestRequest(Method.POST);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(TWTUserNameAndPassword)));
        //    IRestResponse response = client.Execute(request);
        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        var statusCode = JsonConvert.DeserializeObject<dynamic>(response.Content).statusCode;
        //        if (statusCode == 0)
        //        {
        //            Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
        //            return JsonConvert.DeserializeObject<dynamic>(response.Content).eligibleForGame;
        //        }
        //        else
        //        {
        //            Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
        //            return false;
        //        }
        //    }
        //    else
        //    {
        //        Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
        //        return false;
        //    }

        //}

    }
}

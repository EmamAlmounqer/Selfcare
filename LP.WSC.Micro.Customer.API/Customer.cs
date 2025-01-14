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
using System.Configuration;

namespace LP.WSC.Micro.Customer.API
{

    public class Customer
    {
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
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

        public List<string> GetCustomerNumbers(int regID, out ResponseCode responseCode)
        {

            List<string> numbers = new List<string>();
            using (WSCEntities db = new WSCEntities())
            {
                CAS_ServicesIntegration cas_ServicesIntegration = new CAS_ServicesIntegration();

                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID && x.IsActive);
                string bookedNumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber;

                if (registration != null)
                {


                    var numberList = cas_ServicesIntegration.GetRelatedMSISDNs(registration?.CustomerID);
                    if (numberList != null && numberList.ActivatedSIMs?.Count > 0)
                    {
                        numbers.Add(bookedNumber.Remove(6, 3).Insert(6, "***"));
                        foreach (var item in numberList.ActivatedSIMs)
                        {
                            if (item.MSISDN != bookedNumber)
                                numbers.Add(item.MSISDN.Remove(6, 3).Insert(6, "***"));


                        }
                        responseCode = ResponseCode.Success;
                        return numbers;
                    }
                    else
                    {
                        numbers.Add(bookedNumber);
                        responseCode = ResponseCode.Success;
                        return numbers;
                    }
                }
                else
                {
                    responseCode = ResponseCode.EmailNotregistered;
                    return numbers;
                }

            }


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
            string brand = HttpClientContext.Get("Virgin-Brand");
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(productCode) || string.IsNullOrWhiteSpace(productCode))
                {
                    if (brand != null && brand.ToLower() == "friendi")
                        productCode = "5";

                    else
                        productCode = "1";
                }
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
            List<AllowedFeature> allowedFeatures = new List<AllowedFeature>();
            AllowedFeature allowedFeature = new AllowedFeature();
            using (POPlanServices client = new POPlanServices())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID);

                    string brand = HttpClientContext.Get("Virgin-Brand");
                    if (brand != null && brand.ToLower() == "friendi")
                        registration.ProductCode = "5";

                    else
                    {
                        if (registration.ProductCode == null)
                            registration.ProductCode = "1";
                    }



                    if (registration != null && registration.ProductCode != null)
                    {
                        var bookedNumber=db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.ReservationStatus == 3 && x.IsPrimary);

                        if(bookedNumber != null && registration.ProductCode!= bookedNumber.ProductCode)
                        {
                            registration.ProductCode = bookedNumber.ProductCode;
                        }
                        Core.ExternalProductAPIs.Product product = client.GetProductByCode(Convert.ToInt32(registration.ProductCode), out resultCode);
                        System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new List<Core.ExternalProductAPIs.Feature>();
                        ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(registration.ProductCode));
                        if (product != null)
                        {
                            List<string> productResctrections = product?.ProcessRestriction;
                            List<string> OverridedRestrections = new List<string>();
                            List<string> ProcessRestrectionsWhiteListedEmails = ConfigurationManager.AppSettings["ProcessRestrectionsWhiteListedEmails"].Split(',').ToList();

                            if (productResctrections != null)
                            {
                                foreach (string process in ProcessRestrectionsWhiteListedEmails)
                                {
                                    string productCode = process.Split('|')[0];
                                    string restrection = process.Split('|')[1];
                                    List<string> WhiteListedEmails = process.Split('|')[2].ToLower().Split(':').ToList();

                                    if (productCode == registration.ProductCode && productResctrections.Contains(restrection) && !string.IsNullOrEmpty(registration.Email) && WhiteListedEmails.Contains(registration.Email.ToLower()))
                                        productResctrections.Remove(restrection);
                                }
                            }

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
                                VanityLevel = product?.INProfile.VanityLevel,
                                WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                                ProcessRestriction = product?.ProcessRestriction,
                                ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,





                            };

                            if (ProductFeaturesTree.Count > 0 && ProductFeaturesTree != null)
                            {
                                foreach (var ProductFeatures in ProductFeaturesTree)
                                {
                                    allowedFeature = new AllowedFeature();
                                    allowedFeature.Code = ProductFeatures.Code;
                                    allowedFeature.FullName = ProductFeatures.FullName;
                                    allowedFeature.ID = ProductFeatures.ID;
                                    allowedFeature.Name = ProductFeatures.Name;
                                    allowedFeatures.Add(allowedFeature);
                                }

                            }
                            ProductResult.AllowedFeatures = allowedFeatures;
                            //foreach (var item in product.ProductPaymentMethods)
                            //{
                            //    ProductResult.ProductPaymentMethods.Add(new ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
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
    }
}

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

            public List<NumberwithFamilyDetails>GetCustomerNumbers(int regID, out ResponseCode responseCode)
            {
            
            List<string> numbers = new List<string>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            List<Access> access = new List<Access>();
            List<NumberwithFamilyDetails> Numbers=new List<NumberwithFamilyDetails>();

               using (WSCEntities db = new WSCEntities())
                {

                CAS_ServicesIntegration cas_ServicesIntegration = new CAS_ServicesIntegration();
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regID && x.IsActive );
                access = db.Access.Where(X => X.RegID == regID).ToList<Access>();
                if (access != null)
                {
                    foreach (Access _acces in access) { 

                       var numbersWitheAcces1 = db.Booked_Numbers.FirstOrDefault(y => (y.ID == _acces.BookedNumberID && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1) || (y.ID == _acces.BookedNumberID && y.ReservationStatus == (int)ReservationType.autoCancel));
                        if (numbersWitheAcces != null)
                        {
                            numbersWitheAcces.Add(numbersWitheAcces1);
                        }
                    }
                }
               
               
                var primaryNumber = db.Booked_Numbers.FirstOrDefault(y => y.RegId == registration.ID && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1);
                //numbersWitheAcces.Add(primaryNumber);
                numbersWitheAcces.Insert(0, primaryNumber);
                if (registration != null)
                {

                    foreach (Booked_Numbers number in numbersWitheAcces)
                    {

                        Registration registrationForAll = db.Registration.FirstOrDefault(x => x.ID == number.RegId && x.IsActive);
                        Access accessForAll = db.Access.FirstOrDefault(x => x.BookedNumberID == number.ID || regID == x.RegID);
                        var numberList = cas_ServicesIntegration.GetRelatedMSISDNs(registrationForAll?.CustomerID);
                        if (numberList != null && numberList.ActivatedSIMs?.Count > 0)
                        {
                            numbers.Add(number.BookedNumber.Remove(6, 3).Insert(6, "***"));
                            foreach (var item in numberList.ActivatedSIMs)
                            {
                                if (item.MSISDN != number.BookedNumber)
                                    numbers.Add(item.MSISDN.Remove(6, 3).Insert(6, "***"));
                            }
                        }
                        NumberwithFamilyDetails numberwithfamilyDetails = new NumberwithFamilyDetails();
                            numberwithfamilyDetails.RelatedNumber = numbers;
                            numberwithfamilyDetails.MSISDN = number.BookedNumber;
                            if (registrationForAll.PrimaryMSISDN == null)
                            {
                             numberwithfamilyDetails.Name = string.Empty;
                            }
                            else
                            {
                             numberwithfamilyDetails.Name = registrationForAll.PrimaryMSISDN;
                            }
                           
                            numberwithfamilyDetails.Email = registrationForAll.Email;

                        if (number.RegId == accessForAll.RegID  )
                        {
                            numberwithfamilyDetails.AccessTypeID = 2;
                        }
                        else {

                            numberwithfamilyDetails.AccessTypeID = accessForAll.AccessTypeID;

                        }


                        //if (accessForAll.AccessTypeID.ToString() == null)
                        //{
                        //    numberwithfamilyDetails.AccessTypeID = 1;
                        //}
                        //else
                        //{
                        //    numberwithfamilyDetails.AccessTypeID = accessForAll.AccessTypeID;
                        //}
                        numberwithfamilyDetails.AccessTypeName = Enum.GetName(typeof(eAccessType), numberwithfamilyDetails.AccessTypeID).ToString();


                        //if (number.ID == accessForAll.BookedNumberID || number.RegId != accessForAll.RegID)
                        //{
                            numberwithfamilyDetails.IsPrimary = number.IsPrimary;
                        //}
                        //numberwithfamilyDetails.IsPrimary = true;

                        //else {
                        //    numberwithfamilyDetails.IsPrimary = true;
                        //   }
                      
                    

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
            public Product GetCustomerSavedProduct(int regID, out ResponseCode responseCode)
            {
                Product ProductResult = new Product();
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
                                ProductResult = new Product()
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
                                foreach (var item in product.ProductPaymentMethods)
                                {
                                    ProductResult.ProductPaymentMethods.Add(new ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                                }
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

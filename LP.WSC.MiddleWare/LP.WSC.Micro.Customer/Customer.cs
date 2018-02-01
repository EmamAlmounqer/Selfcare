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
using LP.WSC.Micro.Customer.PlanServices;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.Customer
{
    public class Customer
    {
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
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
                if (registration != null)
                {
                    var CRMResult = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = registration.CustomerID });
                    if (CRMResult?.Data != null && !string.IsNullOrEmpty(CRMResult.Data.idnumber))
                    {
                        var numberList = cas_ServicesIntegration.GetIDNumberActivatedSIMs(CRMResult.Data?.idnumber);
                        if (numberList != null && numberList.ActivatedSIMs?.Count > 0)
                        {
                            foreach (var item in numberList.ActivatedSIMs.Where(x=>x.IsActive).ToList())
                                numbers.Add(item.MSISDN.Remove(6, 3).Insert(6, "***"));
                        }
                        responseCode = ResponseCode.Success;
                        return numbers;
                    }
                    else
                    {
                        responseCode = ResponseCode.Success;
                        return numbers;
                    }
                }
                else
                {
                    responseCode = ResponseCode.Success;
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
                        List<PlanServices.ScheduledCustomerPromotion> scheduledCustomerPromotion;
                        using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                        {
                            resultCode = client.GetScheduledCustomerPromotion(Number, out scheduledCustomerPromotion);
                            if (resultCode.ResultStatus == ResultCodeStatus.Success)
                            {
                                if (scheduledCustomerPromotion != null && scheduledCustomerPromotion?.Count > 0)
                                {
                                    foreach (var item in scheduledCustomerPromotion)
                                    {
                                        if (item.Name.ToUpper() == MGMType.MGM.ToString() || item.Name.ToUpper() == MGMType.RefereePromotion.ToString().ToUpper())
                                            promotions.Add(new DataContract.Customer.Promotion { Category = item.ScheduledCustomerPromotionType.ToString(), Description = item.ScheduledCustomerPromotionType.ToString(), Priority = item.Priority, Type = MGMType.MGM.ToString(), Value = MGMInitialValue.ToString() });
                                        else
                                            promotions.Add(new DataContract.Customer.Promotion { Category = item.ScheduledCustomerPromotionType.ToString(), Description = item.ScheduledCustomerPromotionType.ToString(), Priority = item.Priority, Type = item.Name, Value = item.Value });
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

        public void SaveCustomerProduct(string productCode,int regID, out ResponseCode responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserSelectedProduct userSelectedProduct = db.UserSelectedProduct.FirstOrDefault(x => x.RegID == regID);
                if(userSelectedProduct != null)
                {
                    userSelectedProduct.ProductCode = productCode;
                    userSelectedProduct.CreationDate = DateTime.Now;
                    userSelectedProduct.DeviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]??string.Empty;
                }
                else
                {
                    userSelectedProduct = new UserSelectedProduct
                    {
                        ProductCode = productCode,
                        CreationDate = DateTime.Now,
                        DeviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] ?? string.Empty,
                        RegID = regID
                    };
                    db.UserSelectedProduct.Add(userSelectedProduct);
                }
                db.SaveChanges();
                responseCode = ResponseCode.Success;
            }
        }



        public Product GetCustomerSavedProduct(int regID,out ResponseCode responseCode)
        {
            Product ProductResult = new Product();
            using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedProduct userSelectedProduct = db.UserSelectedProduct.FirstOrDefault(x => x.RegID == regID);
                    if (userSelectedProduct != null)
                    {
                        ExternalProductAPIs.Product product = client.GetProductByCode(Convert.ToInt32(userSelectedProduct.ProductCode));
                        if (product != null)
                        {
                            ProductResult = new Product()
                            {
                                CustomerProfile = product?.INProfile?.CustomerProfile,
                                CurrencyDesc = "AED",
                                EndDateTime = product?.EndDate != null ? String.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime(product?.EndDate.ToString())) : string.Empty,
                                Name = product.Name,
                                ProductCode = product.ProductCode,
                                ProductId = product.ProductId,
                                StartDateTime = product?.StartDate != null ? String.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime(product.StartDate.ToString())) : string.Empty,
                                StatusDesc = product.StatusId.ToString(),
                                StatusId = (int)product.StatusId,
                                VanityLevel = product.INProfile.VanityLevel,
                                WithdrawalDateTime = product?.WithdrawalDate != null ? String.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime(product.WithdrawalDate.ToString())) : string.Empty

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




    }
}
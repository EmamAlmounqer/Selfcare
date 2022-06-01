using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.Integration;
using LP.WSC.Micro.DataContract.Product;

namespace LP.WSC.Micro.Product.API
{
    public class Product
    {

        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public DataContract.Product.Product GetProduct(int productId)
        {
            DataContract.Product.Product ProductResult = new DataContract.Product.Product();
            using (POPlanServices client = new POPlanServices())
            {
                Core.ExternalProductAPIs.Product product = client.GetProductById(productId);
                if (product != null)
                {
                    List<string> productResctrections = product?.ProcessRestriction;
                    int regId = -1;
                    if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        Registration registration = new Registration();
                        using (WSCEntities db = new WSCEntities())
                        {
                            registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                        }

                        if (registration != null)
                        {

                            List<string> OverridedRestrections = new List<string>();
                            List<string> ProcessRestrectionsWhiteListedEmails = ConfigurationManager.AppSettings["ProcessRestrectionsWhiteListedEmails"].Split(',').ToList();

                            if (productResctrections != null)
                            {
                                foreach (string process in ProcessRestrectionsWhiteListedEmails)
                                {
                                    string productCode = process.Split('|')[0];
                                    string restrection = process.Split('|')[1];
                                    List<string> WhiteListedEmails = process.Split('|')[2].Split(':').ToList();

                                    if (productCode == registration.ProductCode && productResctrections.Contains(restrection) && !string.IsNullOrEmpty(registration.Email) && WhiteListedEmails.Contains(registration.Email))
                                        productResctrections.Remove(restrection);
                                }
                            }
                        }
                    }

                    ProductResult = new DataContract.Product.Product()
                    {
                        CustomerProfile = product?.INProfile?.CustomerProfile,
                        CurrencyDesc = ConfigurationManager.AppSettings.Get("CurrencyDesc") ?? "SAR",
                        EndDateTime = product?.EndDate.ToWSCFormat(),
                        Name = product.Name,
                        ProductCode = product.ProductCode,
                        ProductId = product.ProductId,
                        StartDateTime = product?.StartDate.ToWSCFormat(),
                        StatusDesc = product.StatusId.ToString(),
                        StatusId = (int)product.StatusId,
                        VanityLevel = product.INProfile.VanityLevel,
                        WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                        ProcessRestriction = productResctrections,
                        ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                        CommitmentDiscountPercent = Convert.ToDouble(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentAvgDiscountPercent.ToString().ToLower())?.Value),
                        CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value)
                    };
                    foreach (var item in product.ProductPaymentMethods)
                    {
                        ProductResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                    }
                }
            }
            return ProductResult;

        }

        public List<DataContract.Product.Product> GetProductList()
        {
            List<DataContract.Product.Product> productListResult = new List<DataContract.Product.Product>();
            DataContract.Product.Product ProductResult = new DataContract.Product.Product();
            using (POPlanServices client = new POPlanServices())
            {
                List<Core.ExternalProductAPIs.Product> productList = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
                if (productList != null && productList.Count > 0)
                {
                    foreach (var product in productList)
                    {
                        ProductResult = new DataContract.Product.Product()
                        {
                            CustomerProfile = product?.INProfile?.CustomerProfile,
                            CurrencyDesc = ConfigurationManager.AppSettings.Get("CurrencyDesc") ?? "SAR",
                            EndDateTime = product?.EndDate.ToWSCFormat(),
                            Name = product.Name,
                            ProductCode = product.ProductCode,
                            ProductId = product.ProductId,
                            StartDateTime = product?.StartDate.ToWSCFormat(),
                            StatusDesc = product.StatusId.ToString(),
                            StatusId = (int)product.StatusId,
                            VanityLevel = product.INProfile?.VanityLevel ?? string.Empty,
                            WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                            ProcessRestriction = product?.ProcessRestriction,
                            ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                            CommitmentDiscountPercent = Convert.ToDouble(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentAvgDiscountPercent.ToString().ToLower())?.Value),
                            CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value)
                        };
                        foreach (var item in product.ProductPaymentMethods)
                        {
                            ProductResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                        }
                        productListResult.Add(ProductResult);
                    }
                }
            }
            return productListResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customerDetails">"key1=value1&key2=value2&key3=value3"</param>
        /// <returns></returns>
        public List<DataContract.Product.Product> SelectProduct(Dictionary<string, string> customerDetails)
        {
            List<AllowedFeature> allowedFeatures = new List<AllowedFeature>();
            AllowedFeature allowedFeature = new AllowedFeature();
            List<DataContract.Product.Product> productListResult = new List<DataContract.Product.Product>();
            DataContract.Product.Product ProductResult = new DataContract.Product.Product();
            //Dictionary<string, string> customerDetailsDic = new Dictionary<string, string>();
            //if (customerDetails != null)
            //    customerDetailsDic = customerDetails.Split('&').Select(part => part.Split('=')).Where(part => part.Length == 2).ToDictionary(sp => sp[0], sp => sp[1]);
            using (POPlanServices client = new POPlanServices())
            {
                System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new List<Core.ExternalProductAPIs.Feature>();
                List<Core.ExternalProductAPIs.Product> productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
                if (productList != null && productList.Count > 0)
                {
                    foreach (var product in productList)
                    {
                        ProductResult = new DataContract.Product.Product()
                        {
                            CustomerProfile = product?.INProfile?.CustomerProfile,
                            CurrencyDesc = ConfigurationManager.AppSettings.Get("CurrencyDesc") ?? "SAR",
                            EndDateTime = product?.EndDate.ToWSCFormat(),
                            Name = product.Name,
                            ProductCode = product.ProductCode,
                            ProductId = product.ProductId,
                            StartDateTime = product?.StartDate.ToWSCFormat(),
                            StatusDesc = product.StatusId.ToString(),
                            StatusId = (int)product.StatusId,
                            VanityLevel = product.INProfile?.VanityLevel ?? string.Empty,
                            WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                            ProcessRestriction = product?.ProcessRestriction,
                            ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                            CommitmentDiscountPercent = Convert.ToDouble(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentAvgDiscountPercent.ToString().ToLower())?.Value),
                            CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value)


                        };
                        ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(product.ProductCode));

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
                            ProductResult.AllowedFeatures = allowedFeatures;
                            allowedFeatures = new List<AllowedFeature>();
                        }

                        foreach (var item in product.ProductPaymentMethods)
                        {
                            ProductResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                        }


                        productListResult.Add(ProductResult);

                    }

                }
            }
            return productListResult;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="customerDetails">"key1=value1&key2=value2&key3=value3"</param>
        /// <returns></returns>
        public DataContract.Product.Product SelectAndSaveProduct(int regId, Dictionary<string, string> customerDetails, out ResponseCode responseCode)
        {
            List<AllowedFeature> allowedFeatures = new List<AllowedFeature>();
            AllowedFeature allowedFeature = new AllowedFeature();
            DataContract.Product.Product productResult = new DataContract.Product.Product();
            List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            //Dictionary<string, string> customerDetailsDic = new Dictionary<string, string>();
            //if (customerDetails != null)
            //    customerDetailsDic = customerDetails.Split('&').Select(part => part.Split('=')).Where(part => part.Length == 2).ToDictionary(sp => sp[0], sp => sp[1]);
            using (POPlanServices client = new POPlanServices())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new List<Core.ExternalProductAPIs.Feature>();
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    Core.POPlanServices.ResultCode resultCode;
                    Booked_Numbers booked_Number = registration.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    Booked_Numbers number = registration.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    UserSelectedPlan CustomerPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                    if (registration != null)
                    {
                        //if (!(!string.IsNullOrEmpty(number?.BookedNumber) && db.UserCreditCard.Any(x => x.RegID == regId && x.IsActive)))
                        //{
                        if (customerDetails != null && customerDetails.Count > 0)
                        {
                           
                            if (registration.ProductCode == null) registration.ProductCode = "1";
                            if (CustomerPlan != null)
                            {
                                product = client.GetProductByCode(Convert.ToInt16(CustomerPlan.ProductCode), out resultCode);
                                registration.ProductCode = CustomerPlan.ProductCode;
                            }
                            else
                            {
                                productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
                                registration.ProductCode = productList.FirstOrDefault()?.ProductCode.ToString();
                            }


                            ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(registration.ProductCode));


                        }
                        else
                        {

                            //product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { MSISDN = booked_Number?.BookedNumber, VanityLevel = booked_Number?.VanityLevels.Id.ToString() ?? "0" });
                            if (registration.ProductCode == null) registration.ProductCode = "1";
                            if (CustomerPlan != null)
                            {
                                product = client.GetProductByCode(Convert.ToInt16(CustomerPlan.ProductCode), out resultCode);
                                registration.ProductCode = CustomerPlan.ProductCode;
                            }
                            else
                            {
                                product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { MSISDN = booked_Number?.BookedNumber, VanityLevel = booked_Number?.VanityLevels.Id.ToString() ?? "0" });
                                registration.ProductCode = productList.FirstOrDefault()?.ProductCode.ToString();
                            }
                            ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(registration.ProductCode));
                            //registration.ProductCode = product.ProductCode.ToString();
                        }
                        // registration.ProductCode = productList.FirstOrDefault()?.ProductCode.ToString();
                        if (registration.ProductCode == null) registration.ProductCode = "1";
                        //}
                        //else
                        //{
                        //    productList.Add(client.GetProductByCode(client.GetProductCode(registration), out resultCode));
                        //}
                        if (number != null && registration.ChannelID.ToUpper() == "DST")
                        {
                            CAS_ServicesIntegration clientCAS = new CAS_ServicesIntegration();
                            //clientCAS.ChangeProduct(number.BookedNumber, productList.FirstOrDefault()?.ProductCode.ToString());
                        }
                        //  CRMWrapper.UpdateCustomerProduct(string.Empty, new UpdateCustomerRequest { contactid = registration.CustomerID, producttype = productList.FirstOrDefault()?.Name });
                        db.SaveChanges();
                    }
                    else
                    {
                        responseCode = ResponseCode.Accountnotfound;
                        return productResult;
                    }
                    if (productList.Count == 0 || productList == null)
                    {

                        productResult = new DataContract.Product.Product()
                        {
                            CustomerProfile = product?.INProfile?.CustomerProfile,
                            CurrencyDesc = ConfigurationManager.AppSettings.Get("CurrencyDesc") ?? "SAR",
                            EndDateTime = product?.EndDate.ToWSCFormat(),
                            Name = product.Name,
                            ProductCode = product.ProductCode,
                            ProductId = product.ProductId,
                            StartDateTime = product?.StartDate.ToWSCFormat(),
                            StatusDesc = product.StatusId.ToString(),
                            StatusId = (int)product.StatusId,
                            VanityLevel = product.INProfile?.VanityLevel ?? string.Empty,
                            WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                            ProcessRestriction = product?.ProcessRestriction,
                            ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                            CommitmentDiscountPercent = Convert.ToDouble(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentAvgDiscountPercent.ToString().ToLower())?.Value),
                            CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value)
                        };
                        foreach (var item in product.ProductPaymentMethods)
                        {
                            productResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                        }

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
                        productResult.AllowedFeatures = allowedFeatures;


                    }

                    else
                    {
                        foreach (var productL in productList)
                        {
                            productResult = new DataContract.Product.Product()
                            {
                                CustomerProfile = productL?.INProfile?.CustomerProfile,
                                CurrencyDesc = ConfigurationManager.AppSettings.Get("CurrencyDesc") ?? "SAR",
                                EndDateTime = productL?.EndDate.ToWSCFormat(),
                                Name = productL.Name,
                                ProductCode = productL.ProductCode,
                                ProductId = productL.ProductId,
                                StartDateTime = productL?.StartDate.ToWSCFormat(),
                                StatusDesc = productL.StatusId.ToString(),
                                StatusId = (int)productL.StatusId,
                                VanityLevel = productL.INProfile?.VanityLevel ?? string.Empty,
                                WithdrawalDateTime = productL?.WithdrawalDate.ToWSCFormat(),
                                ProcessRestriction = productL?.ProcessRestriction,
                                ProductCategory = productL?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                                CommitmentDiscountPercent = Convert.ToDouble(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentAvgDiscountPercent.ToString().ToLower())?.Value),
                                CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value)
                            };
                            foreach (var item in productL.ProductPaymentMethods)
                            {
                                productResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                            }

                        }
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
                        productResult.AllowedFeatures = allowedFeatures;
                    }
                    responseCode = ResponseCode.Success;
                    return productResult;
                }
            }
        }

        public List<DataContract.Product.Product> GetProductsByCategory(string productAttribute)
        {
            List<DataContract.Product.Product> productListResult = new List<DataContract.Product.Product>();
            DataContract.Product.Product ProductResult = new DataContract.Product.Product();
            using (POPlanServices client = new POPlanServices())
            {
                List<Core.ExternalProductAPIs.Product> productList = client.GetProductsByCategory(productAttribute);
                if (productList != null && productList.Count > 0)
                {
                    foreach (var product in productList)
                    {
                        ProductResult = new DataContract.Product.Product()
                        {
                            CustomerProfile = product?.INProfile?.CustomerProfile,
                            CurrencyDesc = ConfigurationManager.AppSettings.Get("CurrencyDesc") ?? "SAR",
                            EndDateTime = product?.EndDate.ToWSCFormat(),
                            Name = product.Name,
                            ProductCode = product.ProductCode,
                            ProductId = product.ProductId,
                            StartDateTime = product?.StartDate.ToWSCFormat(),
                            StatusDesc = product.StatusId.ToString(),
                            StatusId = (int)product.StatusId,
                            VanityLevel = product.INProfile?.VanityLevel ?? string.Empty,
                            WithdrawalDateTime = product?.WithdrawalDate.ToWSCFormat(),
                            ProcessRestriction = product?.ProcessRestriction,
                            ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                            CommitmentDiscountPercent = Convert.ToDouble(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentAvgDiscountPercent.ToString().ToLower())?.Value),
                            CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value)
                        };
                        foreach (var item in product.ProductPaymentMethods)
                        {
                            ProductResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                        }
                        productListResult.Add(ProductResult);
                    }
                }
            }
            return productListResult;
        }
    }
}

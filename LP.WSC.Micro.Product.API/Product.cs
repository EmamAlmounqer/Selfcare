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
            string brand = HttpClientContext.Get("Virgin-Brand");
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
                            productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
                            if (registration.ProductCode == null)
                            {

                                if (brand != null && brand.ToLower() == "friendi")
                                    registration.ProductCode = "5";

                                else
                                    registration.ProductCode = "1";

                            }

                            ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(registration.ProductCode));
                            registration.ProductCode = productList.FirstOrDefault()?.ProductCode.ToString();

                        }
                        else
                        {
                            product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters {ProductId= registration.ProductCode });
                            if (registration.ProductCode == null)
                            {

                                if (brand != null && brand.ToLower() == "friendi")
                                    registration.ProductCode = "5";

                                else
                                    registration.ProductCode = "1";

                            }
                            ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(registration.ProductCode));
                            //registration.ProductCode = product.ProductCode.ToString();
                        }
                        // registration.ProductCode = productList.FirstOrDefault()?.ProductCode.ToString();
                        if (registration.ProductCode == null)
                        {

                            if (brand != null && brand.ToLower() == "friendi")
                                registration.ProductCode = "5";

                            else
                                registration.ProductCode = "1";

                        }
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
            List<AllowedFeature> allowedFeatures = new List<AllowedFeature>();
            AllowedFeature allowedFeature = new AllowedFeature();
            List<DataContract.Product.Product> productListResult = new List<DataContract.Product.Product>();
            DataContract.Product.Product ProductResult = new DataContract.Product.Product();
            using (POPlanServices client = new POPlanServices())
            {
                int regId = -1;
                string Brand = "";
                string SimType = "";
                string DeviceId = "";
                string Process = productAttribute;


                if (ClientContext.Instance != null)
                {
                    if (ClientContext.Instance["RegId"] != null)
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    }

                    if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                    {
                        Brand = HttpClientContext.Get("Virgin-Brand");
                    }
                    else
                        Brand = "Virgin";

                    if (HttpClientContext.Get("Virgin-Device-Id") != null)
                    {
                        DeviceId = HttpClientContext.Get("Virgin-Device-Id");
                    }
                }


                Registration registration = new Registration();
                ESimDetails eSim = new ESimDetails();

                if (regId != -1)
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        eSim = db.ESimDetails.FirstOrDefault(x => x.RegID == regId);
                        if(eSim != null && Convert.ToInt32(eSim.IsValid) == 1)
                        {
                            SimType = (Convert.ToInt32(eSim.IsESIM) == 1) ? "esim" : "sim";
                        }
                        else
                        {
                            SimType = null;
                        }
                    }
                }
                
            Core.ExternalProductAPIs.CustomerParameters Customer = new Core.ExternalProductAPIs.CustomerParameters();
                Customer.ExtraData = new Dictionary<string, string>();
                Customer.ExtraData.Add("Process", Process);
                Customer.ExtraData.Add("SimType", SimType);
                Customer.ExtraData.Add("Brand", Brand);

                List<Core.ExternalProductAPIs.Product> productList = client.SelectProducts(Customer).OrderByDescending(x => x.ProductId).ToList();
                if (productList != null && productList.Count > 0)
                {
                    foreach (var product in productList)
                    {
                        Dictionary<string, string> EligiblityRulesValues = new Dictionary<string, string>();
                        string EligiblityRules = "";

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
                            CommitmentDuration = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value),
                        };

                        if(product.ProductAttributes.Any(x => x.Key.ToLower() == "eligiblityrules"))
                        {
                            EligiblityRules = product.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == "eligiblityrules").Value;
                        }

                        if(EligiblityRules != "")
                        {
                            foreach (var item in EligiblityRules.Split(new[] { '{', '}' })) {
                                if(item != "")
                                {
                                    var values = item.Split(':');
                                    EligiblityRulesValues.Add(values[0].Trim('\"'), values[1].Trim('\"'));
                                }
                            }
                            if (EligiblityRulesValues.Any(x => x.Key.ToLower() == "simtype"))
                            {
                                if (EligiblityRulesValues["SimType"].ToLower() == "physicalsim" || EligiblityRulesValues["SimType"].ToLower() == "esim")
                                {
                                    ProductResult.SimType = EligiblityRulesValues["SimType"];
                                }
                                else { ProductResult.SimType = "both"; }
                            }
                            else { ProductResult.SimType = "both"; }
                        }
                        else
                        {
                            ProductResult.SimType = "both";
                        }

                        foreach (var item in product.ProductPaymentMethods)
                        {
                            ProductResult.ProductPaymentMethods.Add(new DataContract.Product.ProductPaymentMethod { Id = (int)item.PaymentMethodId, Name = item.PaymentMethodId.ToString(), Priority = item.Priority });
                        }
                        productListResult.Add(ProductResult);

                        System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new List<Core.ExternalProductAPIs.Feature>();
                        ProductFeaturesTree = client.GetProductFeaturesList(product.ProductCode);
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


                    }
                }
            }
            return productListResult;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Product;
using VMSA.Common.ErrorHandling;

namespace LP.WSC.Micro.Product
{
    public class ProductOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        public GetProductResponse GetProduct(int ProductId)
        {
            return new GetProductResponse
            {
                Product = new DataContract.Product.Product
                {
                    CurrencyDesc = "AED",
                    CustomerProfile = "Profile1",
                    EndDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1).ToString()),
                    Name = "Product B",
                    ProductCode = 1,
                    ProductId = 2,
                    StartDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.ToString()),
                    StatusDesc = "Active",
                    StatusId = 2,
                    VanityLevel = "1",
                    WithdrawalDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1).ToString()),
                    ProductPaymentMethods = new List<ProductPaymentMethod>
                    {
                        new ProductPaymentMethod {
                            Id=3,
                            Name="Card",
                            Priority=1
                        },
                        new ProductPaymentMethod {
                            Id=2,
                            Name="Balance",
                            Priority=2
                        },
                    }
                },
                Response = (new ValidationMsg())[ResponseCode.Success].Result

            };

        }
        public GetProductListResponse GetProductList()
        {
            return new GetProductListResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                ListProduct = new List<DataContract.Product.Product>
                {
                    new DataContract.Product.Product
                    {
                        CurrencyDesc = "AED",
                        CustomerProfile = "Profile1",
                        EndDateTime = DateTime.Now.AddYears(1).ToString(),
                        Name = "Product B",
                        ProductCode = 1,
                        ProductId = 2,
                        StartDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.ToString()),
                        StatusDesc = "Active",
                        StatusId = 2,
                        VanityLevel = "1",
                        WithdrawalDateTime = DateTime.Now.AddYears(1).ToString(),
                        ProductPaymentMethods = new List<ProductPaymentMethod>
                    {
                        new ProductPaymentMethod {
                            Id=3,
                            Name="Card",
                            Priority=1
                        },
                        new ProductPaymentMethod {
                            Id=2,
                            Name="Balance",
                            Priority=2
                        },
                    }
                    },

                    new DataContract.Product.Product
                    {
                        CurrencyDesc = "AED",
                        CustomerProfile = "Profile2",
                        EndDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1).ToString()),
                        Name = "Product C",
                        ProductCode = 2,
                        ProductId = 3,
                        StartDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.ToString()),
                        StatusDesc = "Active",
                        StatusId = 2,
                        VanityLevel = "1",
                        WithdrawalDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.AddYears(1).ToString()),
                        ProductPaymentMethods = new List<ProductPaymentMethod>
                    {
                        new ProductPaymentMethod {
                            Id=3,
                            Name="Card",
                            Priority=1
                        },
                        new ProductPaymentMethod {
                            Id=2,
                            Name="Balance",
                            Priority=2
                        },
                    }
                    }
                }
            };
        }

    }
}
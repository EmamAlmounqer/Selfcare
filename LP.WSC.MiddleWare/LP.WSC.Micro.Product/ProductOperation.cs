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
        public GetProductResponse GetProduct(int ProductId, string Token)
        {
            return new GetProductResponse
            {
                Product = new DataContract.Product.Product
                {
                    ProductPaymentMethods = new List<ProductPaymentMethod>
                    {
                        new ProductPaymentMethod(),
                        new ProductPaymentMethod()
                    }
                },
                Response = (new ValidationMsg())[ResponseCode.Success].Result

            };
        }

        public GetProductListResponse GetProductList(string Token)
        {
            return new GetProductListResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                ListProduct = new List<DataContract.Product.Product>
                {
                    new DataContract.Product.Product
                    {
                       ProductPaymentMethods = new List<ProductPaymentMethod>
                       {
                           new ProductPaymentMethod(),
                           new ProductPaymentMethod()
                       }
                    },
                    new DataContract.Product.Product
                    {
                       ProductPaymentMethods = new List<ProductPaymentMethod>
                       {
                           new ProductPaymentMethod(),
                           new ProductPaymentMethod()
                       }
                    }
                }
            };
        }

    }
}
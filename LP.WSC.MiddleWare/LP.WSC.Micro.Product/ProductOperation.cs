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
            Product Product = new Product();
            return new GetProductResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                Product = Product.GetProduct(ProductId)
            };

        }
        public GetProductListResponse GetProductList()
        {
            Product Product = new Product();
            return new GetProductListResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                ListProduct = Product.GetProductList()
            };
        }


        public GetProductListResponse SelectProduct(Dictionary<string, string> customerDetails)
        {
            Product Product = new Product();
            return new GetProductListResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                ListProduct = Product.SelectProduct(customerDetails)
            };
        }
     }
}
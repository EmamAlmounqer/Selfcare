using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Product;
using VMSA.Common.ErrorHandling;

namespace LP.WSC.Micro.Product.API
{
    public class ProductOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        public ProductsByCategorynResponse GetProductsByCategory(string productAttribute,string UIProcess)
        {
            Product Product = new Product();
            return new ProductsByCategorynResponse
            {
                ListProduct = Product.GetProductsByCategory(productAttribute, UIProcess),
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
            };
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Product
{


    [DataContract]
    [Serializable]
    public class GetProductListResponse : ReturnResponse
    {
        [DataMember]
        public List<Product> ListProduct { get; set; }
    }

    [DataContract]
    [Serializable]
    public class GetProductResponse : ReturnResponse
    {
        [DataMember]
        public Product Product { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Product
    {
        [DataMember]
        public int ProductId { get; set; }
        [DataMember]
        public int ProductCode { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string StartDateTime { get; set; }
        [DataMember]
        public string EndDateTime { get; set; }
        [DataMember]
        public string WithdrawalDateTime { get; set; }
        [DataMember]
        public int StatusId { get; set; }
        [DataMember]
        public string StatusDesc { get; set; }
        [DataMember]
        public string CustomerProfile { get; set; }
        [DataMember]
        public string VanityLevel { get; set; }
        [DataMember]
        public string CurrencyDesc { get; set; }
        [DataMember]
        public List<string> ProcessRestriction { get; set;}
        [DataMember]
        public string ProductCategory { get; set; }
        [DataMember]
        public List<ProductPaymentMethod> ProductPaymentMethods { get; set; }

        public Product() :base()
            {
            ProductPaymentMethods = new List<ProductPaymentMethod>();
            }
    }
    [DataContract]
    [Serializable]
    public class ProductPaymentMethod
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int Priority { get; set; }
    }



}

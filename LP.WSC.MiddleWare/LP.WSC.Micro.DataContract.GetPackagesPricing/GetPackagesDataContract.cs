using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.GetPackagesPricing
{
    [Serializable]
    [DataContract]
    public class GetPackagesData: ReturnResponse
    {
        [DataMember]
        public List<PackagesPricingTable> PackagesPricingTable { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PackagesPricingTable
    {
        [DataMember]
        public List<int> Plans { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
    }
}

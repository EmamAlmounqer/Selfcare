using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.BusinessSettings;
using LP.WSC.Micro.DataContract.GetPackagesPricing;
using LP.WSC.Micro.DataContract.GetPlans;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;


namespace DataContract.WebSiteAPIs
{
    [Serializable]
    [DataContract]
    public class GetPlansAndPricingTableResponse: ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> AvailablePlans { set; get; }

        [DataMember]
        public string IsOfferActive { get; set; }

        [DataMember]
        public List<LP.WSC.Micro.DataContract.GetPlans.PackagesPricingTable> PackagesPricingTable { set; get; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }

}

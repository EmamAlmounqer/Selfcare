using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.DataContracts.ResponseDataContract
{


       [Serializable]
     [DataContract]
    public class AvailableBundles
    {
         [DataMember]
       public int ServiceID { get; set; }
         [DataMember]
        public string ServiceName { get; set; }
         [DataMember]
        public string ServiceName_ar { get; set; }
         [DataMember]
        public string ServiceDescription { get; set; }
         [DataMember]
        public int DurationDays { get; set; }
         [DataMember]
        public string Renewable { get; set; }
         [DataMember]
        public Decimal ServiceCost { get; set; }
         [DataMember]
        public string Subscribe { get; set; }
         [DataMember]
        public int ServiceTypeid { get; set; }
         [DataMember]
        public string expireDate { get; set; }
         [DataMember]
        public bool isSubscripe { get; set; }
         [DataMember]
        public string RemainingBalance { get; set; }
         [DataMember]
        public string costWithCurrency { get; set; }
         [DataMember]
        public string ServiceDescription_AR { get; set; }
         [DataMember]
        public string subscriptionDetails { get; set; }
         [DataMember]
        public string subscriptionDetails_AR { get; set; }
         [DataMember]
         public string subscriptionBillingType { get; set; }


    }
    [DataContract]
    [Serializable]
     public class AvailableBundlesResponse : ReturnResponse
     {
         [DataMember]

         public List<AvailableBundles> result { set; get; }
     }
       [Serializable]
     [DataContract]
     public class CurrentBundles
     {
       [DataMember]
        public int ServiceID { get; set; }
         [DataMember]
        public string ServiceName { get; set; }
         [DataMember]
        public string ServiceName_ar { get; set; }
         [DataMember]
        public string ServiceStatus { get; set; }
         [DataMember]
        public string CreationDate { get; set; }
         [DataMember]
        public string LastRenewalDate { get; set; }
         [DataMember]
        public string ExpiresOn { get; set; }
         [DataMember]
        public string RenewStatus { get; set; }
         [DataMember]
        public string RemainingBalance { get; set; }
         [DataMember]
        public int ServiceTypeid { get; set; }
         [DataMember]
        public int subscriptionid { get; set; }
         [DataMember]
         public string InitialBalance { get; set; }

     }
    [DataContract]
    [Serializable]
     public class CurrentBundlesResponse : ReturnResponse
     {
         [DataMember]
         public List<CurrentBundles> result { set; get; }
     }
   

   
}

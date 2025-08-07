using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.Customer
{
    [Serializable]
    [DataContract]
    public class SaveVATDetailsResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class ValidateMSISDNResponse : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class CustomerPromotionsResponse : ReturnResponse
    {
        [DataMember]
        public List<Promotion> Promotions { get; set; }
    }



    [Serializable]
    [DataContract]
    public class TerminatedAccountMSISDNResponse : ReturnResponse
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string Status { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SaveCustomerProductResponse : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class CustomerNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<string> Numbers { get; set; }

        public CustomerNumbersResponse() : base()
        {
            Numbers = new List<string>();
        }
    }

    [Serializable]
    [DataContract]
    public class Promotion
    {
        [DataMember]
        public string Category { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public int Priority { get; set; }

    }

    [Serializable]
    [DataContract]
    public enum NumberStatus
    {
        [EnumMember]
        Owned = 1,
        [EnumMember]
        Available = 2,
        [EnumMember]
        NotAvailable = 3
    }


    [Serializable]
    [DataContract]
    public enum MGMTypePromotion
    {
        [EnumMember]
        MGM = 1,
        [EnumMember]
        REFEREEPROMOTION = 2,
        [EnumMember]
        Recurring = 3,
    }

    [Serializable]
    [DataContract]
    public enum CustomerPromotionTypes
    {
        [EnumMember]
        MGM = 1,
        [EnumMember]
        RecurringData = 2,
    }


    [Serializable]
    [DataContract]
    public enum PromoDiscountType
    {
        [EnumMember]
        MGM = 1,
        [EnumMember]
        RecurringData = 2,
        [EnumMember]
        SignupDoubleData = 3,
        [EnumMember]
        BoosterDoubleData = 4,
        [EnumMember]
        Booster = 6,
        [EnumMember]
        DiscountAmount = 5,
    }


    [DataContract]
    [Serializable]
    public class GetCustomerSavedProductResponse : ReturnResponse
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
        public string ProductCategory { get; set; }
        [DataMember]
        public List<string> ProcessRestriction { get; set; }
        //[DataMember]
        //public List<ProductPaymentMethod> ProductPaymentMethods { get; set; }
        [DataMember]
        public List<AllowedFeature> AllowedFeatures { get; set; }
        //public Product() : base()
        //{
        //    ProductPaymentMethods = new List<ProductPaymentMethod>();
        //    AllowedFeatures = new List<AllowedFeature>();
        //}



    }

    //[Serializable]
    //[DataContract]
    //public class ValidateMSISDNResponse : ReturnResponse
    //{

    //}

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

    [DataContract]
    [Serializable]
    public class AllowedFeature
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string FullName { get; set; }
    }

    [DataContract]
    [Serializable]
    public class NumberwithFamilyDetails
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public int AccessTypeID { get; set; }
        [DataMember]
        public string AccessTypeName { get; set; }
        [DataMember]
        public bool IsPrimary { get; set; }
        [DataMember]
        public string Token { get; set; }
        [DataMember]
        public string productcategory { get; set; }
        [DataMember]
        public List<string> RelatedNumber { get; set; }
        [DataMember]
        public int productCode { get; set; }
        [DataMember]
        public string deviceIdentifier { get; set; }
        [DataMember]
        public int Status { set; get; }
        [DataMember]
        public string PUKCode { set; get; }
        [DataMember]
        public string eSIMUrl { set; get; }
        [DataMember]
        public int VanityLevelId { set; get; }
        [DataMember]
        public string RunningReplacementOperation { set; get; }
        [DataMember]
        public string AvatarName { set; get; }
        [DataMember]
        public bool IsMainPlanShare { get; set; }
        [DataMember]
        public bool Is5G { get; set; }

        [DataMember]
        public string JoiningDate { get; set; }
        //[DataMember]
        //public bool IsEligibleForTWT { get; set; }
        [DataMember]
        public string Language { get; set; }
            [DataMember]
        public bool EnableMGM { get; set; }
    }

    [Serializable]
    [DataContract]
    public enum eAccessType
    {
        [EnumMember]
        owner = 1,
        [EnumMember]
        customer = 2,
        [EnumMember]
        user = 3
    }

    //[Serializable]
    //[DataContract]
    //public enum eSimReplacment
    //{
    //    [EnumMember]
    //    EsimReplacementRequested=1,
    //    [EnumMember]
    //    SimReplacementRequested = 2,
    //    [EnumMember]
    //    NoReplacmentRequested = 3
    //}

    [Serializable]
    [DataContract]
    public enum eProcessType
    {
        [EnumMember]
        Regular = 1,
        [EnumMember]
        Family = 2,

    }
    [Serializable]
    [DataContract]
    public class CustomerNumbersResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<NumberwithFamilyDetails> Numbers { get; set; }

        public CustomerNumbersResponseV2() : base()
        {
            Numbers = new List<NumberwithFamilyDetails>();
        }
    }

    [Serializable]
    [DataContract]
    public class SetNumberAvatarResponse : ReturnResponse
    {


    }


    [Serializable]
    [DataContract]
    public class UpdateLangResponse : ReturnResponse
    {


    }



    [Serializable]
    [DataContract]
    public class MigrationProductCodeResponse : ReturnResponse
    {
        [DataMember]
        public string PreviousProductCode { get; set; }

        [DataMember]
        public string NewProductCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public class LinesByCustomerIdResponse : ReturnResponse
    {
        [DataMember]
        public List<LinesDetails> msisdns { get; set; }
        [DataMember]
        public int maxNumberOfMSISDNs { get; set; }
        
    }

    [Serializable]
    [DataContract]
    public class LinesDetails
    {
        [DataMember]
        public string msisdn { get; set; }

        [DataMember]
        public int isPrepaid { get; set; }

        [DataMember]
        public int brandId { get; set; }
    }
   
    
    public class CASMsisdnsResponse
    {
        public List<msisdns> msisdns { get; set; }
        public int maxNumberOfMSISDNs { get; set; }
    }

    public class msisdns
    {
        
        public string msisdn { get; set; }

        
        public int isPrepaid { get; set; }

        
        public int brandId { get; set; }
    }
}

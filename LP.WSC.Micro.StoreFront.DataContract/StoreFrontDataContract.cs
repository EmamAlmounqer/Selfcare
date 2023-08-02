using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.StoreFront.DataContract
{
    [DataContract]
    [Serializable]
    public class Mesurment
    {
        [DataMember(EmitDefaultValue = false)]

        public double Value { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public string Unit { get; set; }
    }

  
    public class HomePageCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]

        public List<Card> HomePageCards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class ChangePlanCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class CategoryListResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<MainCategory> MainCategoryList { get; set; }

    }

    [DataContract]
    [Serializable]
    public class MainCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<SubCategory> SubCategoryList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class SubCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class Card
    {
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Shape { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public List<CardDetails> CardList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class Cards
    {
        [DataMember(EmitDefaultValue = false)]
        public string Shape { get; set; }

        public List<CardDetails> CardList { get; set; }

    }

    [Serializable]
    [DataContract]
    public class Details
    {

        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CardDetails
    {

        [DataMember(EmitDefaultValue = false)]
        public string Type { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string PlanName { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ImageSize { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool WebImage { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Details> DigitalServices { get; set; }//PackagePromotion
        
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
      [DataMember]
        public string ExtraDetails { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Title { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description1 { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description2 { get; set; }
   
        [DataMember(EmitDefaultValue = false)]
        public string Number { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string PlanType { get; set; }

    }
    [Serializable]
    [DataContract]
    public class ExtraDetails
    {
        [DataMember(EmitDefaultValue = false)]

        public Mesurment Minutes { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public Mesurment GBs { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public int SubscriptionPeriod { get; set; }
        [DataMember]
        public int Vanity { get; set; }
        [DataMember]

        public decimal OriginalPrice { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public decimal DiscountedPrice { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public decimal DiscountPercentage { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public decimal DiscountAmount { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public List<Details> OfferDetails { get; set; }
        public List<Details> DigitalServices { get; set; }
    }

}

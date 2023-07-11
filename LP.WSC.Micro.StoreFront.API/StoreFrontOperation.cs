using LP.WSC.Core.General;
using LP.WSC.Micro.StoreFront.DataContract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.StoreFront.API
{
    public class StoreFrontOperation : OperationBase
    {

        public CategoryListResponse CategoryList()
        {

            ExtraDetails extraForPredefinedPlan = new ExtraDetails()
            {
                Minutes = new Mesurment() { Value = 300000000, Unit = "milliseconds" },
                GBs = new Mesurment() { Value = 85899345920, Unit = "bytes" },
                SubscriptionPeriod = 30,
                OriginalPrice = 215,
                DiscountedPrice = 215,
                DiscountPercentage = 0,
                DiscountAmount = 0,
                OfferDetails = new List<Details>
                 {
                        new Details(){  Name="Multi3M50Discount"},
                 }
            };
            #region extra details for numbers
            ExtraDetails extraForNumber = new ExtraDetails()
            {
                Vanity = 0,
                OriginalPrice = 0,
                DiscountedPrice = 0,
                DiscountPercentage = 0,
                DiscountAmount = 0,
            };
            ExtraDetails extraForValueNumber = new ExtraDetails()
            {
                Vanity = 1,
                OriginalPrice = 80,
                DiscountedPrice = 40,
                DiscountPercentage = 50,
                DiscountAmount = 40,

            };
            ExtraDetails extraForRareNumber = new ExtraDetails()
            {
                Vanity = 2,
                OriginalPrice = 400,
                DiscountedPrice = 0,
                DiscountPercentage = 0,
                DiscountAmount = 0,

            };
            ExtraDetails extraForLegendaryNumber = new ExtraDetails()
            {
                Vanity = 4,
                OriginalPrice = 200,
                DiscountedPrice = 0,
                DiscountPercentage = 0,
                DiscountAmount = 0,

            };
            ExtraDetails extraForExoticNumber = new ExtraDetails()
            {
                Vanity = 4,
                OriginalPrice = 2000,
                DiscountedPrice = 0,
                DiscountPercentage = 0,
                DiscountAmount = 0,

            };
            #endregion

            return new CategoryListResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,

                MainCategoryList = new List<MainCategory>()
                {
                     new MainCategory(){
                      Name = "Plans",
                      Order=1,

                      SubCategoryList=new List<SubCategory>()
                      {
                          // SliderBanner ( DefaultBanner + Predefined plan banner) + VerticalCard(PredefinedPlanBanner) + VerticalCard(CustomizedPlanBanner) + HorizontalCard(CustomizedPlanBanner)
                          new SubCategory(){

                              Name="Handpicked plans for you",
                              //Description=String.Empty,
                              Order=1,
                              Cards=new List<Card>()
                              {

                                 new Card()
                                  {
                                      Order=1,
                                      Shape="SliderBanner",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="DefaultBanner",
                                              ImageSize="Small",//??
                                              Title="Create your plan",
                                              Description1 = "lorem ipsum is simply dummy text for printing and typesetting industry.",
                                              Order=1,
                                              CTA="Create your plan",
                                          },
                                           new CardDetails()
                                          {
                                              //general values for store front
                                              Type="PredefinedPlanBanner",// store front
                                              PlanName="Super215New",//store front
                                              ImageSize="Small",
                                              WebImage =true,
                                              DigitalServices=new List<Details>//sf
                                              {
                                                     new Details(){  Name="Anghami"},
                                                     new Details(){  Name="OSN"},
                                                     new Details(){  Name="StarzPlay"},

                                                 },
                                                Order=2,//sf
                                                CTA="PredefinedSpecificPlan",
                                                ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

                                          }

                                      }
                                  },
                                 // VerticalCard(PredefinedPlanBanner)
                                 new Card()
                                  {
                                      Order =2,
                                      Shape="VerticalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              //general values for store front
                                              Type="PredefinedPlanBanner",// store front
                                              PlanName="Super215New",//store front
                                              ImageSize="Small",
                                              WebImage =true,
                                              DigitalServices=new List<Details>//sf
                                              {
                                                     new Details(){  Name="Anghami"},
                                                     new Details(){  Name="OSN"},
                                                     new Details(){  Name="StarzPlay"},

                                              },
                                              Order=1,//sf
                                              CTA="PredefinedSpecificPlan",
                                              ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

                                          }

                                      }
                                 },   
                                 // VerticalCard(PredefinedPlanBanner)
                                 new Card()
                                  {
                                      Order=3,
                                      Shape="VerticalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              //general values for store front
                                              Type="CustomizedPlanBanner",// store front
                                              Title="Create your custom plan",
                                              Description1="Create your custom plan",
                                              //Description2="",
                                              Order=1,

                                          }

                                      }
                                  },
                               // HorizontalCard(CustomizedPlanBanner)

                                        new Card()
                                  {
                                      Order=4,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              //general values for store front
                                              Type="CustomizedPlanBanner",// store front
                                              Title="Create your custom plan",
                                              Description1="Create your custom plan",
                                              Description2="Create your custom plan",
                                              Order=1,

                                          }

                                      }

            }
                               },
                          },
                          // HorizontalCard ( PredefinedPlanBanner)
                          new SubCategory()
                          {
                              Name="E-SIM - only plans",
                              //Description=String.Empty,
                              Order=2,
                              Cards=new List<Card>()
                              {
                                  new Card()
                                  {
                                      Order = 1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              //general values for store front
                                              Type="PredefinedPlanBanner",// store front
                                              PlanName="Super215New",//store front
                                              ImageSize="Small",
                                              WebImage =true,
                                                 DigitalServices=new List<Details>//sf
                                              {
                                                     new Details(){  Name="Anghami"},
                                                     new Details(){  Name="OSN"},
                                                     new Details(){  Name="StarzPlay"},

                                                 },
                                                Order=1,//sf
                                                CTA="PredefinedSpecificPlan",
                                                ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

                                          }
                                  },

                                  },


                               },
                          }
                      },

                      },
                      new MainCategory(){
                      Name = "Numbers",
                      Order=2,
                       SubCategoryList=new List<SubCategory>()
                      {
                          // SwipeCard + DefaultBanner
                          new SubCategory()
                          {
                             // Name= String.Empty,
                             // Description=String.Empty,
                              Order=1,

                              Cards=new List<Card>()
                              {
                                   new Card()
                                  {
                                      Order=1,
                                      Shape="SwipeCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="DefaultBanner",
                                              ImageSize="Small",
                                              Description1 = "Bring your own number",
                                              Order=1,
                                              CTA="Select number"
                                          },
                                          new CardDetails()
                                          {
                                              Type="DefaultBanner",
                                              ImageSize="Small",
                                              Title="Generate number",
                                              Description1 = "we will pick fancy number only for you",
                                              Order=2,
                                              CTA="Generate number"

                                          },
                                        // offers banners

                                      }
                                  }
                                   ,



                                  }
                           },
                          //Basic Numbers HorizontalCard + NumberBanner + DefaultBanner
                          new SubCategory(){

                              Name="Basic Numbers",
                              //Description=String.Empty,
                              Order = 2,
                              Cards =new List<Card>()
                             {
                                  new Card()
                                  {
                                      Order=1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Basic Number",
                                              Number = "0575676523",
                                              Order=1,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForNumber),
                                              CTA="confirmation pop-up",
                                          }
                                      }
                                  },
                                   new Card()
                                  {
                                      Order=2,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {

                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Basic Number",
                                              Number = "0575676523",
                                              Order=2,
                                                                                            CTA="confirmation pop-up",

                                              ExtraDetails=JsonConvert.SerializeObject(extraForNumber)
                                                                                         
                                          }

                                      }
                                  },
                                    new Card()
                                  {
                                      Order=3,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="DefaultBanner",
                                              ImageSize="Large",
                                              Title="0575676523",
                                              Description1 = "we picked this fancy number only for you. Hope you like it.",
                                              Order=3,
                                              CTA = "Select number"


                                          }

                                      }
                                    }
                              },
                          },
                          //Value Numbers HorizontalCard + NumberBanner
                          new SubCategory()
                          {
                              Name="Value Numbers",
                              Description="Get 1 month 4GB & 50min Free (worth 140 SR)",
                              Order=3,

                              Cards=new List<Card>()
                              {

                                    new Card()
                                  {
                                        Order=1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Value Number",
                                              Number = "0575438877",
                                              Order=1,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForValueNumber),
                                              CTA="confirmation pop-up",

                                          }
                                      }

                                  },
                                       new Card()
                                  {
                                      Order =2,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Value Number",
                                              Number = "0575438877",
                                              Order=2,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForValueNumber),
                                              CTA="confirmation pop-up",

                                          }

                                      }
                                       },

                                  }
                           },
                          //Value Numbers HorizontalCard + NumberBanner 
                          new SubCategory()
                          {
                              Name="Rare Numbers",
                              Description="Get 2 month 40 GB & 50min Free (worth 212 SR)",
                              Order=4,

                              Cards=new List<Card>()
                              {

                                    new Card()
                                  {
                                        Order=1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Rare Number",
                                              Number = "0575676556",
                                              Order=1,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForRareNumber),
                                              CTA="confirmation pop-up",

                                          }

                                      }
                                  }
                                    ,
                                     new Card()
                                  {Order = 2,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {

                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Rare Number",
                                              Number = "0575676556",
                                              Order=2,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForRareNumber),
                                                                                            CTA="confirmation pop-up",

                                          }

                                      }
                                  }
                                    ,
                                  }
                           },
                          //Legendary Numbers HorizontalCard + NumberBanner
                          new SubCategory()
                          {
                              Name="Legendary Numbers",
                              Description="Get 3 month 40 GB & 50min Free (worth 318 SR)",
                              Order=5,

                              Cards=new List<Card>()
                              {

                                    new Card()
                                  {Order = 1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Legendary Number",
                                              Number = "0575438877",
                                              Order=1,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
                                              CTA="confirmation pop-up",

                                          }

                                      }
                                  }
                                    ,
                                       new Card()
                                  {Order = 2,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {

                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Legendary Number",
                                              Number = "0575438877",
                                              Order=2,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
                                              CTA="confirmation pop-up",

                                          }

                                      }
                                  }
                                    ,
                                  }
                           },
                           //Exotic Numbers HorizontalCard + NumberBanner
                          new SubCategory()
                          {
                              Name="Exotic Numbers",
                              Description="Get 3 month 6 GB & 120min Free (worth 379 SR)",
                              Order=6,

                              Cards=new List<Card>()
                              {

                                    new Card()
                                  { Order = 1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Exotic Number",
                                              Number = "0575585555",
                                              Order=1,
                                              CTA="confirmation pop-up",
                                              ExtraDetails=JsonConvert.SerializeObject(extraForExoticNumber)
                                          },


                                      }
                                  }
                                    ,
                                       new Card()
                                  {Order = 2,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {

                                          new CardDetails()
                                          {
                                              Type="NumberBanner",
                                              Title="Exotic Number",
                                              Number = "0575585555",
                                              Order=2,
                                              ExtraDetails=JsonConvert.SerializeObject(extraForLegendaryNumber),
                                                                                            CTA="confirmation pop-up",

                                          }

                                      }
                                  }
                                    ,

                                  }
                           },
                      }
                   },
                }
            };
        }
        public HomePageCardsResponse HomePageCards()
        {
            ExtraDetails extraForPredefinedPlan = new ExtraDetails()
            {
                Minutes = new Mesurment() { Value = 300000000, Unit = "milliseconds" },
                GBs = new Mesurment() { Value = 85899345920, Unit = "milliseconds" },
                SubscriptionPeriod = 30,
                OriginalPrice = 215,
                DiscountedPrice = 215,
                DiscountPercentage = 0,
                DiscountAmount = 0,
                OfferDetails = new List<Details>
                 {
                        new Details(){  Name="Multi3M50Discount"},

                 }


            };
            return new HomePageCardsResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,

                HomePageCards = new List<Card>()
                {
                    // HorizontalCard(PredefinedPlanBanner)
                      new Card()
                      {
                          Order =1,
                          Shape="HorizontalCard",
                          CardList=new List<CardDetails>
                          {
                              new CardDetails()
                              {
                                  //general values for store front
                                  Type="PredefinedPlanBanner",// store front
                                  PlanName="Super215New",//store front
                                  ImageSize="Small",
                                  WebImage =true,
                                     DigitalServices=new List<Details>//sf
                                  {
                                         new Details(){  Name="Anghami"},
                                         new Details(){  Name="OSN"},
                                         new Details(){  Name="StarzPlay"},

                                     },
                                    Order=1,//sf
                                    CTA="PredefinedSpecificPlan",
                                    ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

                              }

                          },
                      },
                    // SingleBanner(DefaultBanner)
                      new Card()
                       {
                           Order=2,
                           Shape="HorizontalCard",
                           CardList=new List<CardDetails>
                           {
                               new CardDetails()
                               {
                                   Type="DefaultBanner",
                                   ImageSize="Large",
                                   Title="Explore all plans",
                                   Description1 = "Choose any plan you want for your number.",
                                   CTA="Explore plans",
                                   Order=1,
                               }

                           }
                }
                }
            };


        }
        public ChangePlanCardsResponse ChangePlanCards()
        {
            ExtraDetails extraForPredefinedPlan = new ExtraDetails()
            {
                Minutes = new Mesurment() { Value = 300000000, Unit = "milliseconds" },
                GBs = new Mesurment() { Value = 85899345920, Unit = "milliseconds" },
                SubscriptionPeriod = 30,
                OriginalPrice = 215,
                DiscountedPrice = 215,
                DiscountPercentage = 0,
                DiscountAmount = 0,
                OfferDetails = new List<Details>
                 {
                        new Details(){  Name="Multi3M50Discount"},

                 }


            };
            return new ChangePlanCardsResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,

                Cards = new List<Card>()
                {
                     new Card()
                                  {
                                      Order =1,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              //general values for store front
                                              Type="PredefinedPlanBanner",// store front
                                              PlanName="Super215New",//store front
                                              ImageSize="Small",
                                              WebImage =true,
                                                 DigitalServices=new List<Details>//sf
                                              {
                                                     new Details(){  Name="Anghami"},
                                                     new Details(){  Name="OSN"},
                                                     new Details(){  Name="StarzPlay"},

                                                 },
                                                Order=1,//sf
                                                CTA="PredefinedSpecificPlan",
                                                ExtraDetails=JsonConvert.SerializeObject(extraForPredefinedPlan),

                                          }

                                      }
                },
                     new Card()
                                  {
                                      Order=2,
                                      Shape="HorizontalCard",
                                      CardList=new List<CardDetails>
                                      {
                                          new CardDetails()
                                          {
                                              //general values for store front
                                              Type="CustomizedPlanBanner",// store front
                                              Title="Create your custom plan",
                                              Description1="Create your custom plan",
                                              Description2="Create your custom plan",
                                              Order=1,

                                          }

                                      }

            }
}
            };

        }
    }
}
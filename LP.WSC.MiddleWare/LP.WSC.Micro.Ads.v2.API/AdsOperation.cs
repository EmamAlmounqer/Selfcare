using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Ads;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System.Configuration;

namespace LP.WSC.Micro.Ads.v2.API
{
    public class AdsOperation : OperationBase
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public DismissAdSResponse Dismiss(string MSISDN, int UID)
        {
            DismissAdSResponse Results = new DismissAdSResponse();
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (MSISDN != null)
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                return Results;
            }

            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(b => b.BookedNumber == MSISDN & b.RegId == RegId & b.BookingStatus == 1);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                    return Results;
                }

                PromotionalAds ad = db.PromotionalAds.FirstOrDefault(p => p.ID == UID);
                if (ad == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                    return Results;
                }

                CustomerAdsConsumption consumedAd = db.CustomerAdsConsumption.FirstOrDefault(p => p.BookedNumberID == number.ID & p.RegID == RegId & p.ProAdID == UID);
                if (consumedAd == null)
                {
                    db.CustomerAdsConsumption.Add(new CustomerAdsConsumption
                    {
                        RegID = RegId,
                        ProAdID = UID,
                        BookedNumberID = number.ID,
                        ConsumptionTime = DateTime.Now
                    });

                    db.SaveChanges();
                }

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }


        }

        public GetListOfAdSResponse GetAds(string MSISDN)
        {
            GetListOfAdSResponse Results = new GetListOfAdSResponse();
            Dictionary<string, string> Params = new Dictionary<string, string>();
            Params.Add("PlanIDs", "8,54");
            Params.Add("RechargeOptions", "100");
            Params.Add("SelectedOption", "75");
            Params.Add("URL", "https://edition.cnn.com");


            //int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            //if (MSISDN != null)
            //{
            //    if (!MSISDN.StartsWith(COUNTRY_CODE))
            //    {
            //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            //    }
            //}
            //else
            //{
            //    Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
            //    return Results;
            //}

            //using (WSCEntities db = new WSCEntities())
            //{
            //    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(b => b.BookedNumber == MSISDN & b.RegId == RegId & b.BookingStatus == 1);
            //    if (number == null)
            //    {
            //        Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
            //        return Results;
            //    }

            //    List<int> consumedAds = db.CustomerAdsConsumption.Where(conAds => conAds.RegID == RegId).Select(p => p.ProAdID).ToList();
            //    PromotionalAds ad = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID)).OrderByDescending(p => p.ID).FirstOrDefault();

            //    Dictionary<string, string> Params = new Dictionary<string, string>();
            //    if (ad != null)
            //    {
            //        foreach (ProAdsParams Param in ad.ProAdsParams)
            //        {
            //            Params.Add(Param.ParamKey, Param.ParamValue);
            //        }

            //        Results.UID = ad.ID;
            //        Results.Action = ad.Action;
            //        Results.ActionParams = Params;
            //    }

            //}

            //-----------------------------------return List Of Ads -----------------------------------------------------------------------------

            Results = new GetListOfAdSResponse()
            {
                ListOfAds = new List<GetAdSResponse>()
                {
                    new GetAdSResponse
                    {
                        Action="ChangePlan",
                        Extras=Params,
                        UID=1

                    },
                    new GetAdSResponse
                    {
                        Action="Booster",
                        Extras=Params,
                        UID=2
                    },
                     new GetAdSResponse
                    {
                        Action="CreditCard",
                        Extras=Params,
                        UID=3
                    },
                     new GetAdSResponse
                    {
                        Action="AddFamilySim",
                        Extras=Params,
                        UID=4
                    },
                      new GetAdSResponse
                    {
                        Action="Recharge",
                        Extras=Params,
                        UID=5
                    },
                        new GetAdSResponse
                    {
                        Action="AddIOTDevice",
                        Extras=Params,
                        UID=6
                    }

                }
            };


            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Results;

        }
    }
}

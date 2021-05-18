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

namespace LP.WSC.Micro.Ads.API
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

        public GetAdSResponse GetAds(string MSISDN)
        {
            GetAdSResponse Results = new GetAdSResponse();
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

                List<int> consumedAds = db.CustomerAdsConsumption.Where(conAds => conAds.RegID == RegId).Select(p => p.ProAdID).ToList();
                PromotionalAds ad = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID)).OrderByDescending(p => p.ID).FirstOrDefault();
                //Results.ads = new List<DataContract.Ads.Ads>();
                //foreach (PromotionalAds ad in ads)
                //{
                Dictionary<string, string> Params = new Dictionary<string, string>();
                if (ad != null)
                {
                    foreach (ProAdsParams Param in ad.ProAdsParams)
                    {
                        Params.Add(Param.ParamKey, Param.ParamValue);
                    }

                    //Results.Add(new DataContract.Ads.Ads
                    //{
                    Results.UID = ad.ID;
                    Results.Action = ad.Action;
                    Results.ActionParams = Params;
                }
                //else
                //{
                //    return null;
                //}
                //});
                //}
            }


            //Results.UID = 1;
            //Results.Action = "ChangePlan";
            //Results.ActionParams = new Dictionary<string, string>
            //   {
            //            {"PlanIDs","1,2"},
            //            {"RechargeOptions","50,100"},
            //            {"SelectedOption","75"},
            //            {"url","https://edition.cnn.com"}
            //  };

            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Results;

        }
    }
}

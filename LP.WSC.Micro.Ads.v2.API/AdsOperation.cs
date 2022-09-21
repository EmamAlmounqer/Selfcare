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
            int RegId = 0;
            GetListOfAdSResponse Results = new GetListOfAdSResponse();
            
            try { RegId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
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

                List<int> consumedAds = db.CustomerAdsConsumption.Where(conAds => conAds.RegID == RegId && conAds.BookedNumberID == number.ID).Select(p => p.ProAdID).ToList();
                List<PromotionalAds> ads = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID)).OrderByDescending(p => p.ID).ToList();
                Results.ListOfAds = new List<GetAdS>();
                Dictionary<string, string> Params;
                if (ads != null && ads.Count >= 1)
                {
                    foreach (PromotionalAds ad in ads)
                    {
                        Params = new Dictionary<string, string>();
                        foreach (ProAdsParams Param in ad.ProAdsParams)
                        {
                            Params.Add(Param.ParamKey, Param.ParamValue);
                        }

                        GetAdS _listOfAds = new GetAdS();

                        _listOfAds.UID = ad.ID;
                        _listOfAds.Action = ad.Action;
                        _listOfAds.Extras = Params;

                        Results.ListOfAds.Add(_listOfAds);
                    }
                }
                GetAdS oGetAdS = new GetAdS();

                oGetAdS.UID = 9;
                oGetAdS.Action = "RedeemPromotion";
                oGetAdS.Extras = new Dictionary<string, string>();
                Results.ListOfAds.Add(oGetAdS);

            }

            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Results;

        }
    }
}

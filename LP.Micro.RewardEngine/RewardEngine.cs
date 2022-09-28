using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using LP.Micro.DataContact.RewardEngine;
using System.Web.Http.Filters;
using System.Data.Entity;

namespace LP.Micro.RewardEngine
{
    public class RewardEngine : ISRewardEngine
    {
        public void RewardEquations()
        {
            // chances will be in 10000%  D
            // no duplicate in reward chances  D
            // random number between 1 and 10000 depend on it will select the reward
            // the percentage will divide on number of reward in RewardChances
            // the number of applied offers will exclude from percentage of the day 
            // then will calculate the new percetage for all existing rewards
            // adding suggested promoCode 
            // 10% percetage of 
        }

        private decimal GetRewardChance(int rewardId)
        {
            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                decimal rewardChance = db.RewardSlices.Where(x => x.Id == rewardId).FirstOrDefault().RewardChance.Value;
                // 0.200

                // get count of applied offers for this reward
                int rewardChancesCount = db.RewardHistories.Where(x => x.RewardId == rewardId && DbFunctions.TruncateTime(x.RedeemDate) == DbFunctions.TruncateTime(DateTime.Now)).Count();
                //5
                decimal new1 = rewardChance / rewardChancesCount++;

                //     rewardItem.
            }

            return decimal.MinValue;
        }
        class RewardChance
        {
            public int RewardID { get; set; }

            public string Name { get; set; }

            public double Chance { get; set; }
        }

        private RewardChance FindClosestChance(List<RewardChance> chances, int randomNumber)
        {

            return
                (from chance in chances
                 let difference = Math.Abs(chance.Chance - randomNumber)
                 orderby difference, Math.Abs(chance.Chance), chance.Chance descending
                 select chance
                ).FirstOrDefault();
        }
        public GetRewardListWithChancesResponse GetRewardListWithChances(string MSISDN)
        {
            GetRewardListWithChancesResponse returnParam = new GetRewardListWithChancesResponse();
            List<RewardItem> RewardList = new List<RewardItem>();
            List<RewardChance> chances = new List<RewardChance>();

            Random random = new Random();
            int randomNO = random.Next(1, 10000);

            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                var rewardChancesList = db.RewardChances.Include(x => x.RewardSlice);
                chances = rewardChancesList.Select(x => new RewardChance()
                {
                    RewardID = x.RewardID,
                    Chance = (double)(x.RewardConcurrences.Value * 10000),
                    Name = x.RewardSlice.Name
                }).ToList();
                var nearest = FindClosestChance(chances, randomNO);

                RewardList = rewardChancesList.Select(x => new RewardItem()
                {
                    RewardID = x.RewardID,
                    Chance = x.RewardConcurrences.Value,
                    Name = x.RewardSlice.Name
                }).ToList();
               
                var lastRewardHistory = db.RewardHistories.OrderByDescending(x => x.RedeemDate).FirstOrDefault(x => x.MSISDN == MSISDN);
                DateTime date = lastRewardHistory != null ? lastRewardHistory.RedeemDate : DateTime.MinValue;

                returnParam.Date = MSISDN != null ? date : DateTime.MinValue;
            }
            returnParam.RewardList = RewardList;
            returnParam.Response.Code = 8;
            returnParam.Response.IsSuccess = true;
            returnParam.Response.SuccessMessage = "Success.";
            returnParam.Response.ErrorMessage = "";
            return returnParam;
        }

        public booleanResult RedeemReward(string MSISDN, int RewardId, int ProductCode)
        {

            booleanResult returnParam = new booleanResult();
            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                RewardSlice rewardDetaild = db.RewardSlices.FirstOrDefault(x => x.Id == RewardId);

                if (rewardDetaild != null)
                {
                    if (rewardDetaild.TypeId == 1)
                    {
                        using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                        {
                            var AddPromoresult = client.RedeemPromotion(ProductCode, rewardDetaild.PromoID ?? 0, rewardDetaild.PluginCode, MSISDN, null, null);
                        }

                        RewardHistory _rewardHistory = new RewardHistory();
                        _rewardHistory.MSISDN = MSISDN;
                        _rewardHistory.RedeemDate = DateTime.Now;
                        _rewardHistory.RewardId = RewardId;
                        db.RewardHistories.Add(_rewardHistory);
                        db.SaveChanges();

                    }
                    else if (rewardDetaild.TypeId == 2)
                    {

                    }
                    else if (rewardDetaild.TypeId == 3)
                    {

                    }
                    else
                    {
                        returnParam.Response.Code = -3;
                        returnParam.Response.IsSuccess = false;
                        returnParam.Response.SuccessMessage = "";
                        returnParam.Response.ErrorMessage = "RewardTypeNotExist.";
                        return returnParam;
                    }
                }
                else
                {
                    returnParam.Response.Code = -3;
                    returnParam.Response.IsSuccess = false;
                    returnParam.Response.SuccessMessage = "";
                    returnParam.Response.ErrorMessage = "RewardNotExist.";
                    return returnParam;
                }

            }

            returnParam.Response.Code = 8;
            returnParam.Response.IsSuccess = true;
            returnParam.Response.SuccessMessage = "Success.";
            returnParam.Response.ErrorMessage = "";
            return returnParam;
        }

        public GetRewardHistoryResponse GetRewardHitory(string MSISDN)
        {
            GetRewardHistoryResponse returnParam = new GetRewardHistoryResponse();
            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                List<RewardHistory> lRewardHistory = db.RewardHistories.Where(x => x.MSISDN == MSISDN).ToList();

                if (lRewardHistory != null && lRewardHistory.Count > 1)
                {
                    foreach (var reward in lRewardHistory)
                    {
                        RewardHistory _rewardHistory = new RewardHistory();
                        _rewardHistory.MSISDN = reward.MSISDN;
                        _rewardHistory.RewardId = reward.RewardId;
                        _rewardHistory.RedeemDate = reward.RedeemDate;

                        lRewardHistory.Add(_rewardHistory);
                    }
                }

                returnParam.Response.Code = 8;
                returnParam.Response.IsSuccess = true;
                returnParam.Response.SuccessMessage = "Success.";
                returnParam.Response.ErrorMessage = "";
                return returnParam;
            }
        }

        public async Task<bool> CallNotification(string NotificationURL, string ExtraData, string UserName, string Password, string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", int systemCallerId = 1)
        {

            var dateTime = DateTime.Now;
            string CorrelationId = "WSC-" + Guid.NewGuid().ToString();


            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(NotificationURL);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                    if (!string.IsNullOrWhiteSpace(UserName) && !string.IsNullOrWhiteSpace(Password))
                    {
                        var authenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", UserName, Password)));

                        var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
                    }
                    client.DefaultRequestHeaders.Add("RequestDate", dateTime.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                    HttpResponseMessage response = await client.PostAsJsonAsync<PostEventData>(string.Format(ExtraData), postEventData);
                    return true;


                }
            }
            catch (HttpRequestException e)
            {
                return false;
            }
            catch (Exception ex)
            {

                return false;
            }



        }
    }
}
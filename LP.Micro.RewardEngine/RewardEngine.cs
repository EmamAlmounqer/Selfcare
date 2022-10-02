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
using System.Configuration;
using System.Threading;
using Newtonsoft.Json;

namespace LP.Micro.RewardEngine
{
    public class RewardEngine : ISRewardEngine
    {
        private static int upperBoundOfRandomNumber = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UpperBoundOfRandomNumber"));
        private static int lowerBoundOfRandomNumber = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LowerBoundOfRandomNumber"));
       
        private static readonly Random random = new Random();
        public static int GetRandomNumber()
        {
            return random.Next(lowerBoundOfRandomNumber, upperBoundOfRandomNumber + 1);
        }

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
        private LP.Micro.DataContact.RewardEngine.RewardChance GetReward(List<LP.Micro.DataContact.RewardEngine.RewardChance> chances, int randomNumber)
        {
            return chances.Where(item => (randomNumber >= item.From) && (randomNumber <= item.To)).FirstOrDefault();
        }
        private List<LP.Micro.DataContact.RewardEngine.RewardChance> GetRewardChanceRange(List<RewardItem> rewardList)
        {
            List<LP.Micro.DataContact.RewardEngine.RewardChance> chances = new List<LP.Micro.DataContact.RewardEngine.RewardChance>();
            int count = 1;
            decimal y = upperBoundOfRandomNumber / 100;
            foreach (var item in rewardList)
            {
                LP.Micro.DataContact.RewardEngine.RewardChance chance = new LP.Micro.DataContact.RewardEngine.RewardChance();
                if (count == 1)
                {
                    chance.ChanceId = item.ChanceID;
                    chance.RewardId = item.RewardID;
                    chance.From = lowerBoundOfRandomNumber;
                    chance.To = (int)(item.Chance * y);
                    count++;
                }
                else
                {
                    chance.ChanceId = item.ChanceID;
                    chance.RewardId = item.RewardID;
                    chance.From = chances.LastOrDefault().To + 1;
                    chance.To = chance.From + (int)(item.Chance * y);
                }
                chances.Add(chance);
            }
            LP.Micro.DataContact.RewardEngine.RewardChance lastChance = chances.LastOrDefault();
            if (lastChance.To > upperBoundOfRandomNumber) lastChance.To = upperBoundOfRandomNumber;
            return chances;
        }
        public GetRewardListWithChancesResponse GetRewardListWithChances(string MSISDN)
        {
            GetRewardListWithChancesResponse returnParam = new GetRewardListWithChancesResponse();
            List<RewardItem> RewardList = new List<RewardItem>();

            int randomNO = GetRandomNumber();

            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                var rewardChancesList = db.RewardChances.Include(x => x.RewardSlice);
                RewardList = rewardChancesList.Select(x => new RewardItem()
                {
                    ChanceID = x.Id,
                    RewardID = x.RewardID,
                    Chance = x.RewardAccuracy.Value,
                    Name = x.RewardSlice.Name
                }).ToList();

                var RewardChances = GetRewardChanceRange(RewardList);
                LP.Micro.DataContact.RewardEngine.RewardChance reward = GetReward(RewardChances, randomNO);

                returnParam.SuggestedRewardId = reward.RewardId;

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

        public RedeeemRewardResponse RedeemReward(string MSISDN, int RewardId, int ProductCode)
        {

            RedeeemRewardResponse returnParam = new RedeeemRewardResponse();
            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                RewardSlice rewardDetail = db.RewardSlices.FirstOrDefault(x => x.Id == RewardId);
                returnParam.RewardName = rewardDetail.Name;

                if (rewardDetail != null)
                {
                    if (rewardDetail.TypeId == 1)
                    {
                        using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                        {
                            var AddPromoresult = client.RedeemPromotion(ProductCode, rewardDetail.PromoID ?? 0, rewardDetail.PluginCode, MSISDN, null, null);
                            returnParam.PromotionDetails = JsonConvert.DeserializeObject<PromotionDTO>(AddPromoresult.PromotionDTO.Value);
                        }
                        RewardHistory _rewardHistory = new RewardHistory();
                        _rewardHistory.MSISDN = MSISDN;
                        _rewardHistory.RedeemDate = DateTime.Now;
                        _rewardHistory.RewardId = RewardId;
                        db.RewardHistories.Add(_rewardHistory);
                        db.SaveChanges();
                    }
                    else if (rewardDetail.TypeId == 2)
                    {

                    }
                    else if (rewardDetail.TypeId == 3)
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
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
using System.ServiceModel;
using System.ServiceModel.Channels;
using LP.WSC.Micro.ExternalApis;

namespace LP.Micro.RewardEngine
{
    public class RewardEngine : ISRewardEngine
    {
        private static int upperBoundOfRandomNumber = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UpperBoundOfRandomNumber"));
        private static int lowerBoundOfRandomNumber = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LowerBoundOfRandomNumber"));
        private static int ProductCode = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ProductCode"));

        private static int PeriodToCheckRedeemPromoInHours = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PeriodToCheckRedeemPromoInHours"));



        private static readonly Random random = new Random();
        public static int GetRandomNumber()
        {
            return random.Next(lowerBoundOfRandomNumber, upperBoundOfRandomNumber + 1);
        }
        public void RewardEquations()
        {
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
                    chance.SliceId = item.SliceId;
                    chance.RewardId = item.RewardID;
                    chance.From = lowerBoundOfRandomNumber;
                    chance.To = (int)(item.Chance * y);
                    count++;
                }
                else
                {
                    chance.SliceId = item.SliceId;
                    chance.RewardId = item.RewardID;
                    chance.From = chances.LastOrDefault().To + 1;
                    chance.To = chance.From + (int)(item.Chance * y);
                }
                chances.Add(chance);
            }
            //LP.Micro.DataContact.RewardEngine.RewardChance lastChance = chances.LastOrDefault();
            //if (lastChance.To > upperBoundOfRandomNumber) lastChance.To = upperBoundOfRandomNumber;
            return chances;
        }
        public GetRewardListWithChancesResponse GetRewardListWithChances(string MSISDN)
        {
            GetRewardListWithChancesResponse returnParam = new GetRewardListWithChancesResponse();
            List<RewardItem> RewardList = new List<RewardItem>();


            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                List<RewardChance> rewardChancesList = db.RewardChances.Include(x => x.RewardSlice).ToList();
                //----------------------------------------------------
                RewardList = ModifyRewardChances(rewardChancesList);
                //----------------------------------------------------

                var RewardListWithChancesGreaterThanZero = RewardList.Where(x => x.Chance > 0).ToList();
                var RewardChances = GetRewardChanceRange(RewardListWithChancesGreaterThanZero);
                upperBoundOfRandomNumber = RewardChances.LastOrDefault().To;
                int randomNO = GetRandomNumber();
                LP.Micro.DataContact.RewardEngine.RewardChance reward = GetReward(RewardChances, randomNO);

                returnParam.SuggestedSliceId = reward.SliceId;

                var lastRewardHistory = db.RewardHistories.OrderByDescending(x => x.RedeemDate).FirstOrDefault(x => x.MSISDN == MSISDN);
                DateTime date = lastRewardHistory != null ? lastRewardHistory.RedeemDate : DateTime.MinValue;

                returnParam.Date = MSISDN != null ? date : DateTime.MinValue;
            }


            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                RewardList.ForEach(x => x.RewardValue = client.EvaluatePromotion(ProductCode, (int)x.PromoId, x.PluginCode, MSISDN, null, null)?.PromotionDTO?.Value?.Replace("_", "-"));

                // var AddPromoresult = client.RedeemPromotion(1, rewardChance.RewardSlice.PromoID ?? 0, rewardChance.RewardSlice.PluginCode, MSISDN, null, null);
                //returnParam.PromotionDetails = JsonConvert.DeserializeObject<PromotionDTO>(AddPromoresult.PromotionDTO.Value);
                //double duration = Convert.ToDouble(returnParam.PromotionDetails.Duration);
                //returnParam.PromotionDetails.Validity = DateTime.Now.AddDays(duration);
            }
            returnParam.RewardList = RewardList;
            returnParam.Response.Code = 8;
            returnParam.Response.IsSuccess = true;
            returnParam.Response.SuccessMessage = "Success.";
            returnParam.Response.ErrorMessage = "";
            return returnParam;
        }

        public RedeeemRewardResponse RedeemReward(string MSISDN, int SliceId, int ProductCode)
        {

            RedeeemRewardResponse returnParam = new RedeeemRewardResponse();

            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                var lastRewardHistory = db.RewardHistories.OrderByDescending(x => x.RedeemDate).FirstOrDefault(x => x.MSISDN == MSISDN);
                DateTime date = lastRewardHistory != null ? lastRewardHistory.RedeemDate : DateTime.MinValue;
                if (Helpers.RedeemRewardEnable(date))
                {

                    RewardChance rewardChance = db.RewardChances.Include(x => x.RewardSlice).FirstOrDefault(x => x.Id == SliceId);
                    returnParam.RewardName = rewardChance.RewardSlice.Name;

                    if (rewardChance != null && rewardChance.RewardSlice != null)
                    {
                        if (rewardChance.RewardSlice.TypeId == 1)
                        {
                            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                            {
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    var AddPromoresult = client.RedeemPromotion(ProductCode, rewardChance.RewardSlice.PromoID ?? 0, rewardChance.RewardSlice.PluginCode, MSISDN, null, null);
                                    returnParam.PromotionDetails = JsonConvert.DeserializeObject<PromotionDTO>(AddPromoresult.PromotionDTO.Value);
                                    double duration = Convert.ToDouble(returnParam.PromotionDetails.Duration);
                                    returnParam.PromotionDetails.Validity = DateTime.Now.AddDays(duration);
                                }
                            }
                            RewardHistory _rewardHistory = new RewardHistory();
                            _rewardHistory.MSISDN = MSISDN;
                            _rewardHistory.RedeemDate = DateTime.Now;
                            _rewardHistory.RewardId = rewardChance.RewardSlice.Id;
                            db.RewardHistories.Add(_rewardHistory);
                            db.SaveChanges();
                        }
                        else if (rewardChance.RewardSlice.TypeId == 2)
                        {

                        }
                        else if (rewardChance.RewardSlice.TypeId == 3)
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
                else
                {
                    returnParam.Response.Code = -3;
                    returnParam.Response.IsSuccess = false;
                    returnParam.Response.SuccessMessage = "";
                    returnParam.Response.ErrorMessage = "NotEligableRightNow.";
                    return returnParam;
                }

                }
                else
                {
                    returnParam.Response.Code = -3;
                    returnParam.Response.IsSuccess = false;
                    returnParam.Response.SuccessMessage = "";
                    returnParam.Response.ErrorMessage = "NotEligableRightNow.";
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

        public List<RewardItem> ModifyRewardChances(List<RewardChance> List)
        {

            decimal DataCounter10 = 0;
            decimal DataCounter20 = 0;
            decimal DataCounter50 = 0;
            decimal DataCounter100 = 0;
            decimal DataCounter1024 = 0;
            decimal OnNetVoiceCounter = 0;
            decimal CallsCounter = 0;
            decimal CreditCounter = 0;
            decimal RewardCounter = 0;
            decimal JackpotCounter = 0;


            decimal Total = 0;

            List<RewardItem> RewardList = new List<RewardItem>();
            RewardList = List.Select(x => new RewardItem()
            {
                SliceId = x.Id,
                RewardID = x.RewardID,
                Chance = x.RewardAccuracy.Value,
                Name = x.RewardSlice.Name,
                PluginCode = x.RewardSlice.PluginCode,
                PromoId = x.RewardSlice.PromoID,

            }).ToList();
            //----------------------------------

            using (RewardEngineEntities db = new RewardEngineEntities())
            {

                DateTime FromDate = DateTime.Now.AddHours(-1 * (PeriodToCheckRedeemPromoInHours));
                var history = db.RewardHistories.Where(x => x.RedeemDate <= DateTime.Now && x.RedeemDate >= FromDate).GroupBy(x => x.RewardSlice).ToList();
                foreach (var _history in history)
                {


                    switch (_history.Select(x => x.RewardId).FirstOrDefault())
                    {
                        case 1:
                            DataCounter10 = DataCounter10 + _history.Count();
                            break;
                        case 2:
                            DataCounter20 = DataCounter20 + _history.Count();
                            break;
                        case 3:
                            DataCounter50 = DataCounter50 + _history.Count();
                            break;
                        case 4:
                            DataCounter100 = DataCounter100 + _history.Count();
                            break;
                        case 5:
                            DataCounter1024 = DataCounter1024 + _history.Count();
                            break;
                        case 6:
                            OnNetVoiceCounter = OnNetVoiceCounter + _history.Count();
                            break;
                        case 7:
                            CallsCounter = CallsCounter + _history.Count();
                            break;
                        case 8:
                            CreditCounter = CreditCounter + _history.Count();
                            break;
                        case 9:
                            RewardCounter = RewardCounter + _history.Count();
                            break;
                        case 10:
                            JackpotCounter = JackpotCounter + _history.Count();
                            break;


                    }
                }

                Total = DataCounter10 + DataCounter20 + DataCounter50 + DataCounter100 + DataCounter1024 + OnNetVoiceCounter + CallsCounter + CreditCounter + RewardCounter + JackpotCounter;
                decimal DataPercentage10 = 0, DataPercentage20 = 0, DataPercentage50 = 0, DataPercentage100 = 0, DataPercentage1024 = 0, OnNetVoicePercentage = 0, CallsPercentage = 0, CreditPercentage = 0, RewardPercentage = 0, JackpotPercentage = 0;

                if (Total > 0)
                {


                    DataPercentage10 = (DataCounter10 / Total) * 100;
                    DataPercentage20 = (DataCounter20 / Total) * 100;
                    DataPercentage50 = (DataCounter50 / Total) * 100;
                    DataPercentage100 = (DataCounter100 / Total) * 100;
                    DataPercentage1024 = (DataCounter1024 / Total) * 100;
                    OnNetVoicePercentage = (OnNetVoiceCounter / Total) * 100;
                    CallsPercentage = (CallsCounter / Total) * 100;
                    CreditPercentage = (CreditCounter / Total) * 100;
                    RewardPercentage = (RewardCounter / Total) * 100;
                    JackpotPercentage = (JackpotCounter / Total) * 100;

                }

                DataPercentage10 = Math.Round(DataPercentage10, 0, MidpointRounding.ToEven);
                DataPercentage20 = Math.Round(DataPercentage20, 0, MidpointRounding.ToEven);
                DataPercentage50 = Math.Round(DataPercentage50, 0, MidpointRounding.ToEven);
                DataPercentage100 = Math.Round(DataPercentage100, 0, MidpointRounding.ToEven);
                DataPercentage1024 = Math.Round(DataPercentage1024, 0, MidpointRounding.ToEven);
                OnNetVoicePercentage = Math.Round(OnNetVoicePercentage, 0, MidpointRounding.ToEven);
                CallsPercentage = Math.Round(CallsPercentage, 0, MidpointRounding.ToEven);
                CreditPercentage = Math.Round(CreditPercentage, 0, MidpointRounding.ToEven);
                RewardPercentage = Math.Round(RewardPercentage, 0, MidpointRounding.ToEven);
                JackpotPercentage = Math.Round(JackpotPercentage, 0, MidpointRounding.ToEven);

                int Data10ModifyCount = 0;
                int Data20ModifyCount = 0;
                int Data50ModifyCount = 0;
                int Data100ModifyCount = 0;
                int Data1024ModifyCount = 0;
                int OnNetVoiceModifyCount = 0;
                int CallsModifyCount = 0;
                int CreditModifyCount = 0;
                int RewardModifyCount = 0;
                int JackpotModifyCount = 0;

                //-----------------------------------
                decimal Data10Discountvalue = 0;
                decimal Data20Discountvalue = 0;
                decimal Data50Discountvalue = 0;
                decimal Data100Discountvalue = 0;
                decimal Data1024Discountvalue = 0;
                decimal OnNetVoiceDiscountvalue = 0;
                decimal CallDiscountvalue = 0;
                decimal CreditDiscountvalue = 0;
                decimal RewardDiscountvalue = 0;
                decimal JackpotDiscountvalue = 0;

                //-------------List of Orginal Total Chance per type-----------------//

                List<OrginalTotalChancePertype> OTCPT = new List<OrginalTotalChancePertype>() {
                new OrginalTotalChancePertype()
                {
                    Total=RewardList.Where(x => x.RewardID == 1).Sum(y=>y.Chance),
                    RewardId =1

                },
               new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 2).Sum(y => y.Chance),
                    RewardId =2

                },
               new OrginalTotalChancePertype()
                {
                    Total=RewardList.Where(x => x.RewardID == 3).Sum(y => y.Chance),
                    RewardId=3

                },
               new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 4).Sum(y => y.Chance),
                    RewardId=4

                },
               new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 5).Sum(y => y.Chance),
                    RewardId=5

                },
                new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 6).Sum(y => y.Chance),
                    RewardId=6

                },
                 new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 7).Sum(y => y.Chance),
                    RewardId=7

                },
                  new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 8).Sum(y => y.Chance),
                    RewardId=8

                },
                   new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 8).Sum(y => y.Chance),
                    RewardId=9

                },
                    new OrginalTotalChancePertype()
                {
                    Total= RewardList.Where(x => x.RewardID == 8).Sum(y => y.Chance),
                    RewardId=10

                },

            }
                ;


                foreach (var Reward in RewardList)
                {
                    OTCPT.FirstOrDefault(x => x.RewardId == 1).Total = RewardList.Where(x => x.RewardID == 1).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 2).Total = RewardList.Where(x => x.RewardID == 2).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 3).Total = RewardList.Where(x => x.RewardID == 3).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 4).Total = RewardList.Where(x => x.RewardID == 4).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 5).Total = RewardList.Where(x => x.RewardID == 5).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 6).Total = RewardList.Where(x => x.RewardID == 6).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 7).Total = RewardList.Where(x => x.RewardID == 7).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 8).Total = RewardList.Where(x => x.RewardID == 8).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 9).Total = RewardList.Where(x => x.RewardID == 8).Sum(y => y.Chance);
                    OTCPT.FirstOrDefault(x => x.RewardId == 10).Total = RewardList.Where(x => x.RewardID == 8).Sum(y => y.Chance);


                    if (Reward.RewardID == 1 && Data10ModifyCount == 0)
                    {
                        if (DataPercentage10 != 0)
                        {

                            Data10Discountvalue = ((Reward.Chance * DataPercentage10 / 100) * RewardList.Where(x => x.RewardID == 1).Count());

                            RewardList.Where(x => x.RewardID != 1).ToList().ForEach(y => y.Chance = (((Data10Discountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 1).Chance * RewardList.Where(x => x.RewardID == 1).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 1).ToList().ForEach(y => y.Chance = (((100 - DataPercentage10) * RewardList.Where(x => x.RewardID == 1).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 1).Count());


                            RewardList.Sum(z => z.Chance);
                            Data10ModifyCount = Data10ModifyCount + 1;

                            decimal a = RewardList.Sum(x => x.Chance);
                        }

                    }

                    if (Reward.RewardID == 2 && Data20ModifyCount == 0)
                    {
                        if (DataPercentage20 != 0)
                        {

                            Data20Discountvalue = ((Reward.Chance * DataPercentage20 / 100) * RewardList.Where(x => x.RewardID == 2).Count());

                            RewardList.Where(x => x.RewardID != 2).ToList().ForEach(y => y.Chance = (((Data20Discountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 2).Chance * RewardList.Where(x => x.RewardID == 2).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 2).ToList().ForEach(y => y.Chance = (((100 - DataPercentage20) * RewardList.Where(x => x.RewardID == 2).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 2).Count());


                            RewardList.Sum(z => z.Chance);
                            Data20ModifyCount = Data20ModifyCount + 1;

                            decimal a = RewardList.Sum(x => x.Chance);
                        }

                    }

                    if (Reward.RewardID == 3 && Data10ModifyCount == 0)
                    {
                        if (DataPercentage50 != 0)
                        {

                            Data50Discountvalue = ((Reward.Chance * DataPercentage50 / 100) * RewardList.Where(x => x.RewardID == 3).Count());

                            RewardList.Where(x => x.RewardID != 3).ToList().ForEach(y => y.Chance = (((Data50Discountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 3).Chance * RewardList.Where(x => x.RewardID == 3).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 3).ToList().ForEach(y => y.Chance = (((100 - DataPercentage50) * RewardList.Where(x => x.RewardID == 3).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 3).Count());


                            RewardList.Sum(z => z.Chance);
                            Data50ModifyCount = Data50ModifyCount + 1;

                            decimal a = RewardList.Sum(x => x.Chance);
                        }

                    }

                    if (Reward.RewardID == 4 && Data100ModifyCount == 0)
                    {
                        if (DataPercentage100 != 0)
                        {

                            Data100Discountvalue = ((Reward.Chance * DataPercentage100 / 100) * RewardList.Where(x => x.RewardID == 4).Count());

                            RewardList.Where(x => x.RewardID != 4).ToList().ForEach(y => y.Chance = (((Data100Discountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 4).Chance * RewardList.Where(x => x.RewardID == 4).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 4).ToList().ForEach(y => y.Chance = (((100 - DataPercentage100) * RewardList.Where(x => x.RewardID == 4).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 4).Count());


                            RewardList.Sum(z => z.Chance);
                            Data100ModifyCount = Data100ModifyCount + 1;

                            decimal a = RewardList.Sum(x => x.Chance);
                        }

                    }

                    if (Reward.RewardID == 5 && Data1024ModifyCount == 0)
                    {
                        if (DataPercentage10 != 0)
                        {

                            Data1024Discountvalue = ((Reward.Chance * DataPercentage1024 / 100) * RewardList.Where(x => x.RewardID == 5).Count());

                            RewardList.Where(x => x.RewardID != 5).ToList().ForEach(y => y.Chance = (((Data1024Discountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 5).Chance * RewardList.Where(x => x.RewardID == 5).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 5).ToList().ForEach(y => y.Chance = (((100 - DataPercentage1024) * RewardList.Where(x => x.RewardID == 5).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 5).Count());


                            RewardList.Sum(z => z.Chance);
                            Data1024ModifyCount = Data1024ModifyCount + 1;

                            decimal a = RewardList.Sum(x => x.Chance);
                        }

                    }

                    if (Reward.RewardID == 6 && OnNetVoiceModifyCount == 0)
                    {
                        if (OnNetVoicePercentage != 0)
                        {
                            OnNetVoiceDiscountvalue = ((Reward.Chance * OnNetVoicePercentage / 100) * RewardList.Where(x => x.RewardID == 6).Count());

                            RewardList.Where(x => x.RewardID != 6).ToList().ForEach(y => y.Chance = (((OnNetVoiceDiscountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 6).Chance * RewardList.Where(x => x.RewardID == 6).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 6).ToList().ForEach(y => y.Chance = (((100 - CallsPercentage) * RewardList.Where(x => x.RewardID == 2).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 6).Count());

                            RewardList.Sum(z => z.Chance);
                            OnNetVoiceModifyCount = OnNetVoiceModifyCount + 1;

                            decimal v = RewardList.Sum(x => x.Chance);

                        }
                    }

                    if (Reward.RewardID == 7 && CallsModifyCount == 0)
                    {
                        if (CallsPercentage != 0)
                        {
                            CallDiscountvalue = ((Reward.Chance * CallsPercentage / 100) * RewardList.Where(x => x.RewardID == 7).Count());

                            RewardList.Where(x => x.RewardID != 7).ToList().ForEach(y => y.Chance = (((CallDiscountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 7).Chance * RewardList.Where(x => x.RewardID == 7).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 7).ToList().ForEach(y => y.Chance = (((100 - CallsPercentage) * RewardList.Where(x => x.RewardID == 2).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 7).Count());

                            RewardList.Sum(z => z.Chance);
                            CallsModifyCount = CallsModifyCount + 1;

                            decimal v = RewardList.Sum(x => x.Chance);

                        }
                    }
                    if (Reward.RewardID == 8 && CreditModifyCount == 0)
                    {
                        if (CreditPercentage != 0)
                        {
                            CreditDiscountvalue = ((Reward.Chance * CreditPercentage / 100) * RewardList.Where(x => x.RewardID == 8).Count());

                            RewardList.Where(x => x.RewardID != 8).ToList().ForEach(y => y.Chance = (((CreditDiscountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 8).Chance * RewardList.Where(x => x.RewardID == 8).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 8).ToList().ForEach(y => y.Chance = (((100 - CreditPercentage) * RewardList.Where(x => x.RewardID == 8).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 8).Count());


                            RewardList.Sum(z => z.Chance);
                            CreditModifyCount = CreditModifyCount + 1;

                            decimal c = RewardList.Sum(x => x.Chance);
                        }

                    }


                    if (Reward.RewardID == 9 && RewardModifyCount == 0)
                    {
                        if (RewardPercentage != 0)
                        {
                            RewardDiscountvalue = ((Reward.Chance * RewardPercentage / 100) * RewardList.Where(x => x.RewardID == 4).Count());

                            RewardList.Where(x => x.RewardID != 9).ToList().ForEach(y => y.Chance = (((RewardDiscountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 9).Chance * RewardList.Where(x => x.RewardID == 9).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 9).ToList().ForEach(y => y.Chance = (((100 - RewardPercentage) * RewardList.Where(x => x.RewardID == 9).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 9).Count());


                            RewardList.Sum(z => z.Chance);
                            RewardModifyCount = RewardModifyCount + 1;

                            decimal n = RewardList.Sum(x => x.Chance);
                        }
                    }


                    if (Reward.RewardID == 10 && JackpotModifyCount == 0)
                    {
                        if (JackpotPercentage != 0)
                        {
                            JackpotDiscountvalue = ((Reward.Chance * JackpotPercentage / 100) * RewardList.Where(x => x.RewardID == 5).Count());

                            RewardList.Where(x => x.RewardID != 10).ToList().ForEach(y => y.Chance = (((JackpotDiscountvalue * OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / (100 - (RewardList.FirstOrDefault(x => x.RewardID == 10).Chance * RewardList.Where(x => x.RewardID == 10).Count()))) + OTCPT.FirstOrDefault(x => x.RewardId == y.RewardID).Total) / RewardList.Where(x => x.RewardID == y.RewardID).Count());
                            RewardList.Where(x => x.RewardID == 10).ToList().ForEach(y => y.Chance = (((100 - JackpotPercentage) * RewardList.Where(x => x.RewardID == 10).Sum(x => y.Chance)) / 100) / RewardList.Where(x => x.RewardID == 10).Count());


                            RewardList.Sum(z => z.Chance);
                            JackpotModifyCount = JackpotModifyCount + 1;

                            decimal b = RewardList.Sum(x => x.Chance);
                        }
                    }




                }






                decimal e = RewardList.Sum(x => x.Chance);


                return RewardList;
            }
        }

    }
}
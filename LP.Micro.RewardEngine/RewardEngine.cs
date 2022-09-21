using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.Micro.DataContact.RewardEngine;

namespace LP.Micro.RewardEngine
{
    public class RewardEngine
    {

        public void RewardEquations(string email)
        {

        }

        public GetRewardListWithChancesResponse GetRewardListWithChances(string email)
        {
            GetRewardListWithChancesResponse returnParam = new GetRewardListWithChancesResponse();
            List<RewardItem> RewardList = new List<RewardItem>();

            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                List<RewardSlice> rewardSlice = db.RewardSlices.ToList();
                foreach (RewardSlice DBReward in rewardSlice)
                {
                    RewardItem reward = new RewardItem();
                    reward.Name = DBReward.Name;
                    reward.RewardID = DBReward.Id;
                    reward.Chance = DBReward.RewardChance ?? 0;

                    RewardList.Add(reward);
                }
            }

            returnParam.RewardList = RewardList;
            returnParam.Response.Code = 8;
            returnParam.Response.IsSuccess = true;
            returnParam.Response.SuccessMessage = "Success.";
            returnParam.Response.ErrorMessage = "";
            return returnParam;
        }

        public booleanResult InsertReward(string MSISDN, int RewardId)
        {
            booleanResult returnParam = new booleanResult();
            using (RewardEngineEntities db = new RewardEngineEntities())
            {
                RewardHistory _RewardHistories = new RewardHistory();
                _RewardHistories.MSISDN = MSISDN;
                _RewardHistories.RedeemDate = DateTime.Now;
                _RewardHistories.RewardId = RewardId;
                db.RewardHistories.Add(_RewardHistories);
                db.SaveChanges();

            }

            returnParam.Response.Code = 8;
            returnParam.Response.IsSuccess = true;
            returnParam.Response.SuccessMessage = "Success.";
            returnParam.Response.ErrorMessage = "";
            return returnParam;
        }
    }
}
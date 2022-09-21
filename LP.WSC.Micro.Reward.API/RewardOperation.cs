using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Reward;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Reward.API.V1
{
    public class RewardOperation : OperationBase
    {
        public ConfirmWinResponse ConfirmWin(string msisdn,int RewardId)
        {
            return new ConfirmWinResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
            };
        }
        public EligibilityResponse DailyRewardsEligibility(string msisdn)
        {

            return new EligibilityResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                CanSpin = true,
                Date = DateTime.Now.ToWSCFormat(),

                Rewards = new List<LP.WSC.Micro.DataContract.Reward.Reward>()
                {
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 1,
                       Name = "Data",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 2,
                        Name = "Calls",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 3,
                        Name = "Credit",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 4,
                        Name = "Data",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 5,
                        Name = "Calls",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 6,
                        Name = "Credit",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 7,
                        Name = "Data",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 8,
                        Name = "Calls",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 9,
                        Name = "Data",
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 10,
                        Name = "Credit",
                       Percentage = 10,
                   }
                }
            };
        }
    }

}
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
        public ConfirmWinResponse ConfirmWin(string msisdn)
        {
            return new ConfirmWinResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
            };
        }
        public EligibilityResponse Eligibility(string msisdn)
        {
            return new EligibilityResponse
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result,
                CanSpin = true,
                Date = DateTime.Now,
                Rewards = new List<LP.WSC.Micro.DataContract.Reward.Reward>()
                {
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 1,
                       Percentage = 10,
                   },
                   new LP.WSC.Micro.DataContract.Reward.Reward()
                   {
                       Id = 2,
                       Percentage = 20,
                   }
                }
            };
        }
    }

}
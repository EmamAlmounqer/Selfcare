using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Reward;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace LP.WSC.Micro.Reward.API.V1
{
    public class RewardOperation : OperationBase
    {
        public ConfirmWinResponse ConfirmWin(string msisdn, int SliceId)
        {
            using (RewardEngine.SRewardEngineClient client = new RewardEngine.SRewardEngineClient())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers booked_Number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == msisdn && (x.ReservationStatus == 3 || x.ReservationStatus == 1));
                    if (booked_Number == null || string.IsNullOrEmpty(booked_Number.ProductCode))
                        return new ConfirmWinResponse { Response = (new ValidationMsg())[ResponseCode.BookedNumberNotExistOrNotCommited].Result };

                    int ProductCode = Convert.ToInt16(booked_Number.ProductCode);

                    var result = client.RedeemReward(msisdn, SliceId, ProductCode);
                    if (!result.Response.IsSuccess)
                        return new ConfirmWinResponse
                        {
                            Response = new ResponseResult()
                            {
                                Code = result.Response.Code,
                                ErrorMessage = result.Response.ErrorMessage,
                                IsSuccess = result.Response.IsSuccess,
                                SuccessMessage = result.Response.SuccessMessage
                            }

                        };

                    DateTime? validity = result.PromotionDetails.Validity;
                    if (validity == DateTime.MinValue)
                        validity = null;

                    return new ConfirmWinResponse
                    {
                        RewardName = result.RewardName,
                        PromotionDetails = new PromotionDTO
                        {
                            ID = result.PromotionDetails.ID,
                            Type = result.PromotionDetails.Type,
                            Unit = result.PromotionDetails.Unit,
                            PromotionDuration = result.PromotionDetails.PromotionDuration,
                            Value = result.PromotionDetails.Value,
                            Validity = validity.ToWSCFormat()
                        },
                        Response = (new ValidationMsg())[ResponseCode.Success].Result,
                    };
                }
            }
        }
        public EligibilityResponse DailyRewardsEligibility(string MSISDN)
        {
            using (RewardEngine.SRewardEngineClient client = new RewardEngine.SRewardEngineClient())
            {
                var result = client.GetRewardListWithChances(MSISDN);
                if (result == null || (result != null && !result.Response.IsSuccess))
                {
                    return new EligibilityResponse
                    {
                        Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result,
                    };
                }
                Tuple<bool, string> tuple = GetRemainingTime(result.Date);

                DateTime? RedemtionDate = result.Date;
                if (result.Date == DateTime.MinValue)
                    RedemtionDate = null;

                return new EligibilityResponse()
                {
                    Response = new ResponseResult()
                    {
                        Code = result.Response.Code,
                        ErrorMessage = result.Response.ErrorMessage,
                        IsSuccess = result.Response.IsSuccess,
                        SuccessMessage = result.Response.SuccessMessage
                    },
                    Date = RedemtionDate.ToWSCFormat(),
                    SuggestedSliceId = result.SuggestedSliceId,
                    RemainingTime = tuple == null ? "" : tuple.Item2,
                    CanSpin = tuple == null ? default : tuple.Item1,
                    Rewards = result.RewardList.Select(x => new LP.WSC.Micro.DataContract.Reward.Reward()
                    {
                        Id = x.SliceId,
                        RewardId = x.RewardID,
                        Name = x.Name,
                        Percentage = Decimal.Round(x.Chance, 2)
                    }).ToList()
                };
            }
        }
        private Tuple<bool, string> GetRemainingTime(DateTime lastRedeemDate)
        {
            DateTime now = DateTime.Now;

            // if the customer has no RewardHistory, so he can spin the wheel any time
            if (lastRedeemDate == DateTime.MinValue)
                return Tuple.Create(true, string.Empty);

            var day = now.Subtract(lastRedeemDate).Days;

            // if the last redeem date before yesterday, the customer can spin the wheel any time
            if (day > 0 || now.Date.Year > lastRedeemDate.Date.Year || now.Date.Month > lastRedeemDate.Date.Month)
                return Tuple.Create(true, string.Empty);

            if (day == 0)
            {
                TimeSpan timeSpan = new TimeSpan(23, 59, 59);
                TimeSpan remainingTime = timeSpan - (now.TimeOfDay - lastRedeemDate.TimeOfDay);
                return Tuple.Create(false, remainingTime.ToString(@"hh\:mm\:ss"));
            }
            return null;
        }
    }
}
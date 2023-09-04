using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Reward;
using System;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.Reward.API.V1
{
    public class RewardOperation : OperationBase
    {
        private static int nextSpinTime_Hours = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NextSpinTime.Hours"));
        private static int nextSpinTime_Minutes = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NextSpinTime.Minutes"));
        private static int nextSpinTime_Seconds = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NextSpinTime.Seconds"));
        public ConfirmWinResponse ConfirmWin(string msisdn, int SliceId)
        {
            int regId = default;
            try { regId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
            catch
            {
                return new ConfirmWinResponse() { Response = new ValidationMsg()[ResponseCode.CallloginFirst].Result };
            }
            using (RewardEngine.SRewardEngineClient client = new RewardEngine.SRewardEngineClient())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var booked_Number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == msisdn && p.BookingStatus == 1);
                    if (booked_Number == null)
                    {
                        return new ConfirmWinResponse { Response = new ValidationMsg()[ResponseCode.Incorrect_PhoneNumber].Result };
                    }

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
                            Type = result.PromotionDetails.Type.Replace('_', '-'),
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
        public EligibilityResponse DailyRewardsEligibility(string msisdn)
        {
            EligibilityResponse _eligibilityResponse = new EligibilityResponse();
            using (RewardEngine.SRewardEngineClient client = new RewardEngine.SRewardEngineClient())
            {
                int regId = default;
                try { regId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
                catch
                {
                    _eligibilityResponse.Response = new ValidationMsg()[ResponseCode.CallloginFirst].Result;
                    return _eligibilityResponse;
                }

                using (WSCEntities db = new WSCEntities())
                {
                    var booked_Number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == msisdn && p.BookingStatus == 1);
                    if (booked_Number == null)
                    {
                        _eligibilityResponse.Response = new ValidationMsg()[ResponseCode.Incorrect_PhoneNumber].Result;
                        return _eligibilityResponse;
                    }
                }

                var result = client.GetRewardListWithChances(msisdn);
                if (result == null || (result != null && !result.Response.IsSuccess))
                {
                    _eligibilityResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return _eligibilityResponse;

                }
                Tuple<bool, string> remainingTime = GetRemainingTime(result.Date);

                DateTime? RedemptionDate = result.Date;
                if (result.Date == DateTime.MinValue)
                    RedemptionDate = null;

                //return new EligibilityResponse()
                //{
                _eligibilityResponse.Response = new ResponseResult()
                {
                    Code = result.Response.Code,
                    ErrorMessage = result.Response.ErrorMessage,
                    IsSuccess = result.Response.IsSuccess,
                    SuccessMessage = result.Response.SuccessMessage
                };
                _eligibilityResponse.Date = RedemptionDate.ToWSCFormat();
                _eligibilityResponse.SuggestedSliceId = result.SuggestedSliceId;
                _eligibilityResponse.RemainingTime = remainingTime == null ? "" : remainingTime.Item2;
                _eligibilityResponse.CanSpin = remainingTime == null ? default : remainingTime.Item1;
                _eligibilityResponse.Rewards = result.RewardList.Select(x => new LP.WSC.Micro.DataContract.Reward.Reward()
                {
                    Id = x.SliceId,
                    RewardId = x.RewardID,
                    Name = x.Name,
                    Percentage = Decimal.Round(x.Chance, 2),
                    RewardValue=x.RewardValue
                }).ToList();
                //};

                return _eligibilityResponse;
            }
        }
        private Tuple<bool, string> GetRemainingTime(DateTime lastRedeemDate)
        {
            DateTime now = DateTime.Now;

            //if the customer has no RewardHistory, so he can spin the wheel any time
            if (lastRedeemDate == DateTime.MinValue)
                return Tuple.Create(true, string.Empty);

            TimeSpan duration = new TimeSpan(nextSpinTime_Hours, nextSpinTime_Minutes, nextSpinTime_Seconds);
            DateTime nextSpinTime = lastRedeemDate.Add(duration);

            if (now >= nextSpinTime)
                return Tuple.Create(true, string.Empty);

            TimeSpan remainingTime = nextSpinTime.Subtract(now);

            if (now < nextSpinTime)
                return Tuple.Create(false, remainingTime.ToString());

            return null;
        }
    }
}
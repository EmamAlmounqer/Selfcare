using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.Reward;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;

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
                    //Booked_Numbers booked_Number = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == msisdn && (x.ReservationStatus == 3 || x.ReservationStatus == 1) );
                    //if (booked_Number == null || string.IsNullOrEmpty(booked_Number.ProductCode))
                    //    return new ConfirmWinResponse { Response = (new ValidationMsg())[ResponseCode.BookedNumberNotExistOrNotCommited].Result };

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
                            Validity = validity.ToWSCFormat(true)
                        },
                        Response = (new ValidationMsg())[ResponseCode.Success].Result,
                    };
                }
            }
        }
        public EligibilityResponse DailyRewardsEligibility(string msisdn)
        {
            using (RewardEngine.SRewardEngineClient client = new RewardEngine.SRewardEngineClient())
            {
                int regId = default;
                try { regId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
                catch
                {
                    return new EligibilityResponse() { Response = new ValidationMsg()[ResponseCode.CallloginFirst].Result };
                }

                using (WSCEntities db = new WSCEntities())
                {
                    var booked_Number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == msisdn && p.BookingStatus == 1);
                    if (booked_Number == null)
                    {
                        return new EligibilityResponse { Response = new ValidationMsg()[ResponseCode.Incorrect_PhoneNumber].Result };
                    }
                }

                var result = client.GetRewardListWithChances(msisdn);
                if (result == null || (result != null && !result.Response.IsSuccess))
                {
                    return new EligibilityResponse
                    {
                        Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result,
                    };
                }
                Tuple<bool, string> remainingTime = GetRemainingTime(result.Date);

                DateTime? RedemptionDate = result.Date;
                if (result.Date == DateTime.MinValue)
                    RedemptionDate = null;

                return new EligibilityResponse()
                {
                    Response = new ResponseResult()
                    {
                        Code = result.Response.Code,
                        ErrorMessage = result.Response.ErrorMessage,
                        IsSuccess = result.Response.IsSuccess,
                        SuccessMessage = result.Response.SuccessMessage
                    },
                    Date = RedemptionDate.ToWSCFormat(true),
                    SuggestedSliceId = result.SuggestedSliceId,
                    RemainingTime = remainingTime == null ? "" : remainingTime.Item2,
                    CanSpin = remainingTime == null ? default : remainingTime.Item1,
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

            //if the customer has no RewardHistory, so he can spin the wheel any time
            if (lastRedeemDate == DateTime.MinValue)
                return Tuple.Create(true, string.Empty);

            TimeSpan duration = new TimeSpan(nextSpinTime_Hours, nextSpinTime_Minutes, nextSpinTime_Seconds);
            DateTime nextSpinTime = lastRedeemDate.Add(duration);

            if (now >= nextSpinTime)
                return Tuple.Create(true, string.Empty);

            TimeSpan remainingTime = nextSpinTime.Subtract(now);

            if (now < nextSpinTime)
                return Tuple.Create(true, remainingTime.ToString(@"hh\:mm\:ss"));
          
            return null;
        }
    }
}
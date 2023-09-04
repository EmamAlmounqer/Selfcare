using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.Micro.DataContact.RewardEngine
{
    [Serializable]
    [DataContract]
    public abstract class ReturnResponse
    {
        [DataMember]
        public ResponseResult Response { get; set; }

        public ReturnResponse()
        {
            Response = new ResponseResult();
        }
    }
    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public string SuccessMessage { get; set; }
        [DataMember]
        public int Code { get; set; }
        [DataMember]
        public string ErrorMessage { get; set; }

        public ResponseResult()
        {

            IsSuccess = false;
            SuccessMessage = string.Empty;
            Code = 0;
            ErrorMessage = string.Empty;
        }
    }
    public class RewardChance
    {
        public int From { get; set; }
        public int To { get; set; }
        public int RewardId { get; set; }
        public int SliceId { get; set; }
    }
    public class PromotionDTO
    {
        public int ID { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public string Value { get; set; }
        public string Duration { get; set; }
        public string PromotionDuration { get; set; }
        public DateTime Validity { get; set; }

    }
    [Serializable]
    [DataContract]
    public class RedeeemRewardResponse : ReturnResponse
    {
        [DataMember]
        public string RewardName { get; set; }
        [DataMember]
        public PromotionDTO PromotionDetails { get; set; }

    }
    [Serializable]
    [DataContract]
    public class GetRewardListWithChancesResponse : ReturnResponse
    {
        [DataMember]
        public List<RewardItem> RewardList { get; set; }

        [DataMember]
        public DateTime Date { get; set; }
        [DataMember]
        public int SuggestedSliceId { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetRewardHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<RewardHistory> Rewardhitory { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RewardHistory : ReturnResponse
    {

        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public int RewardId { get; set; }
        [DataMember]
        public System.DateTime RedeemDate { get; set; }

    }

    [Serializable]
    [DataContract]
    public class RewardItem
    {
        [DataMember]
        public int SliceId { get; set; }

        //[DataMember]
        //public int ChanceID { get; set; }

        [DataMember]
        public int RewardID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public decimal Chance { get; set; }
        [DataMember]
        public int? PromoId { get; set; }
        [DataMember]
        public string PluginCode { get; set; }
        [DataMember]
        public string RewardValue { get; set; }
    }

    [DataContract]
    public class PostEventData
    {
        public PostEventData()
        {
            EventParam = new List<EventParam>();
        }
        [DataMember]
        public List<EventParam> EventParam { get; set; }
    }

    public class EventParam
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Value { get; set; }
    }


    public class OrginalTotalChancePertype
    {
        [DataMember]
        public int RewardId { get; set; }
        [DataMember]
        public decimal Total { get; set; }
    }

}

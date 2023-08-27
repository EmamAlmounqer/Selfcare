using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.Reward
{
    [DataContract]
    [Serializable]
    public class PromotionDTO
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public string PromotionDuration { get; set; }
        [DataMember]
        public string Validity { get; set; }
    }
    [DataContract]
    [Serializable]
    public class ConfirmWinResponse : ReturnResponse
    {
        [DataMember]
        public string RewardName { get; set; }
        [DataMember]
        public PromotionDTO PromotionDetails { get; set; }
    }
    public class Reward
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int RewardId { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public decimal Percentage { get; set; }
        [DataMember]
        public string RewardValue { get; set; }   
    }
    [DataContract]
    [Serializable]
    public class EligibilityResponse : ReturnResponse
    {

        [DataMember]
        public List<Reward> Rewards { get; set; }
        [DataMember]
        public bool CanSpin { get; set; }
        [DataMember]
        public string RemainingTime { get; set; }
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public int SuggestedSliceId { get; set; }

    }
}

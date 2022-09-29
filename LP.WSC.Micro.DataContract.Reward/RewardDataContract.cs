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
    public class ConfirmWinResponse : ReturnResponse
    {

    }
    public class Reward
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public decimal Percentage { get; set; }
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
        public int SuggestedRewardId { get; set; }

    }
}

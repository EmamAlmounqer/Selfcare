using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.Micro.DataContact.RewardEngine
{
    [ServiceContract]
    public interface ISRewardEngine
    {
        [OperationContract]
        void RewardEquations();

        [OperationContract]
        GetRewardListWithChancesResponse GetRewardListWithChances(string MSISDN);

        [OperationContract]
        RedeeemRewardResponse RedeemReward( string MSISDN, int RewardId, int ProductCode);
    }
}

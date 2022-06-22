using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.ChangePlans
{
    [Serializable]
    [DataContract]
    public class ChangePlanResponse : ReturnResponse
    {

        [DataMember]
        public List<PaymentMethod> PaymentMethod { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PaymentMethod
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public double Amount { set; get; }
    }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        [DataMember]
        public bool IsUpgradePlan { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PlanUpgrade : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class PlanUpgradeCostResponse : ReturnResponse
    {
        [DataMember]
        public decimal newPlanPrice { set; get; }

        [DataMember]
        public decimal RefundAmount { set; get; }
        [DataMember]
        public decimal WalletNeededBalance { set; get; }
    }

    [Serializable]
    [DataContract]
    public class RenewNow : ReturnResponse
    {


    }

    [Serializable]
    [DataContract]
    public class ConfirmRenewNow : ReturnResponse
    {


    }

    [Serializable]
    [DataContract]
    public class HasEligiblePlanForUpdateResponse : ReturnResponse
    {
        [DataMember]
        public bool HasEligiblePlanForUpdate{ set; get; }
    }

    [Serializable]
    [DataContract]
    public class RetryRenwalResponse : ReturnResponse
    {
        [DataMember]
        public List<RetryRenwal> RetryRenwal { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RetryRenwal
    {
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public string Status { get; set; }

    }
}

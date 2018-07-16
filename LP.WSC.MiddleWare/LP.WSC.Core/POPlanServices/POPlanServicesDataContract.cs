using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.POPlanServices
{
    public class POPlanServicesDataContract
    {

        public enum ResultCodeStatus
        {

            [System.Runtime.Serialization.EnumMemberAttribute()]
            Success = 1,

            [System.Runtime.Serialization.EnumMemberAttribute()]
            Failure = 2,

            [System.Runtime.Serialization.EnumMemberAttribute()]
            RetryLater = 3,

            [System.Runtime.Serialization.EnumMemberAttribute()]
            SevereFailure = 4,
        }


        public enum POPaymentMethods
        {

            [System.Runtime.Serialization.EnumMemberAttribute()]
            CreditCard = 2,

            [System.Runtime.Serialization.EnumMemberAttribute()]
            Balance = 3,

            [System.Runtime.Serialization.EnumMemberAttribute()]
            MonetaryCounter = 6,

            [System.Runtime.Serialization.EnumMemberAttribute()]
            PromotionAndDiscount = 8,
        }



        public enum ProductKeys
        {
            ProductCategory,
            UIProductCategory,
            CommitmentPeriodMonths,
            CommitmentAvgDiscountPercent
        }


        public enum eProductCategory
        {
            NotSet,
            VVIP,
            VIP,
            Regular
        }

    }
}

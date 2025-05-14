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
        public enum eServiceType
        {
            VOICE_LCL = 1,
            SMS_LCL = 2,
            DATA = 3,
            VOICE_INT = 4,
            SMS_INT = 5,
            DATA_ROM = 6,
            SMS_ROM = 7,
            VOICE_IN_ROM = 8,
            VOICE_OUT_ROM = 9,
            DATA_SOCIAL = 10,
            VOIP = 11,
            NetFlix = 12,
            VOICE_ON_NET = 13,
            SERVICE_CHARGE = 14,
            VOICE_OUT_ROM_LOCAL = 15,
            VOICE_OUT_ROM_HOME = 16,
            VOICE_OUT_ROM_INT = 17,
            ANGHAMI = 18,
            STARZPLAY = 19,
            INSURANCE = 20,
            VOICE_INT_OFF_PEAK = 21,
            SMS_INT_OFF_PEAK = 22,
            CallBarring = 23,
            CarbonFootprint = 24,
            OSN = 25,
            UFC = 26,
            Discovery = 27,
            BluTV = 28,
            VOICE_FLEXI = 29,
            DATA_CAPPED = 30,
            AIRTIME = 31,
            VOICE_CAPPED = 32,
            Cricket = 33

        }
    }
}

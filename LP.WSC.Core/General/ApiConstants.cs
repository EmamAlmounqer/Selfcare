using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public static class ApiConstants
    {

        public static class Headers
        {
            public const string SessionId = "Sessionid";
            public const string VirginDeviceId = "Virgin-Device-Id";
            public const string UserIP = "Userip";
            public const string SecToken = "Sectokn";
            public const string ChannelId = "Channelid";
            public const string LoginId = "Loginid";
            public const string UserAgent = "User-Agent";
            public const string Language = "Lang";
            public const string AppVersion = "Appversion";


            
        }


        public static class QueryParams
        {
            public const string ProductCodes = "productCode";
            public const string MSISDN = "MSISDN";
            public const string Plugins = "plugins";
            public const string IsEligibleForMviva = "IsEligibleForMviva";
            public const string IsIncludePromotion = "isIncludePromotion";
        }



        public static class SRE_Response
        {
            public const string Successful = "000";
            public const string InvalidServiceTypesFormat = "-1";
            public const string PhoneNumberNotFound = "-2";
        }
    }
}

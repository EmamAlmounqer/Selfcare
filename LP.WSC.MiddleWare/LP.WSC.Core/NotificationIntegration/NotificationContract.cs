using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.NotificationIntegration
{
    public class NotificationContract
    {

        public class UpdateCustomerPreferencesRequest
        {

            public List<string> DeviceId { get; set; }
            public List<string> AndroidToken { get; set; }
            public List<string> IOSToken { get; set; }
            public List<string> MSISDN { get; set; }
            public string Email { get; set; }
            public string Lang { get; set; }
            //public bool PushIsEnable { get; set; }
            //public bool InAppIsEnable { get; set; }
            //public bool SMSIsEnable { get; set; }
            //public bool EmailIsEnable { get; set; }
            public string OperationType { get; set; }
            public string ExternalMSISDN { get; set; }
            public UserChannelPermission userChannelPermission { get; set; }
        }

        public class UpdateCustomerPreferencesResponse
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }

        public class UserChannelPermission
        {
            public UserChannelPermission()
            {
                MSISDN = "";
                Email = "";
                Informative_PushIsEnable = true;
                Informative_SMSIsEnable = true;
                Informative_EmailIsEnable = true;
                Campaign_PushIsEnable = true;
                Campaign_SMSIsEnable = true;
                Campaign_EmailIsEnable = true;

            }
            public string MSISDN { get; set; }
            public string Email { get; set; }
            public bool Informative_PushIsEnable { get; set; }
            public bool Informative_SMSIsEnable { get; set; }
            public bool Informative_EmailIsEnable { get; set; }

            public bool Campaign_PushIsEnable { get; set; }
            public bool Campaign_SMSIsEnable { get; set; }
            public bool Campaign_EmailIsEnable { get; set; }
        }

    }
}

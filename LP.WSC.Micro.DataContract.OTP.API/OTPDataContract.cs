using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.OTP.API
{
    public class OTPDataContract{}
    public class RequestOTPResponse : ReturnResponse
    {
        public string RemainigSeconds { get; set; }
    }
    public class Request
    {
        public string MSISDN { get; set; }
        public string Email { get; set; }
    }
}

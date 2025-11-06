using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.SematiIntegration
{
    public class AuthorizationRequest
    {
        public string id { get; set; }
        public string action { get; set; }
        public string service { get; set; }
    }

    public class AuthorizationResponse
    {
        public string status { get; set; }
        public string transId { get; set; }
        public string random { get; set; }
        public string message { get; set; }
        public string trace { get; set; }
    }

    public class CheckStatusRequest
    {
        public string transId { get; set; }
    }

    public class CheckStatusResponse
    {
        public string transId { get; set; }
        public string status { get; set; }
        public string service { get; set; }
        public string token { get; set; }
        public string response { get; set; }
    }
}



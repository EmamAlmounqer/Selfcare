using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.AbsherIntegration
{
    

        public class AbsherCreateJWTTokenRequest
        {
            public bool isDealerApp { get; set; }
            public string nationalityCode { get; set; }
            public string personId { get; set; }
            public string personIdType { get; set; }
            public string serviceName { get; set; }
        }


        public class AbsherCreateJWTTokenResponse
        {
            public bool isSuccess { get; set; }
            public string jwttoken { get; set; }
        }


        public class AbsherGetStatusJwtTokenRequest
        {
            public bool isDealerApp { get; set; }
            public string transactionId { get; set; }
        }

        public class AbsherGetStatusJwtTokenResponse
        {
            public string jwttoken { get; set; }
            public string requestStatus { get; set; }
        }

        public class AbsherUpdateMobileNumberRequest
        {
            public bool isDealerApp { get; set; }
            public string mobileNumber { get; set; }
            public string transactionID { get; set; }
        }

        public class AbsherUpdateMobileNumberResponse
        {
            public bool isSuccess { get; set; }
            public string jwttoken { get; set; }
        }
    }


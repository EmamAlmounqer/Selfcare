using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public class SessionTimeOutException : Exception
    {
        public SessionTimeOutException()
        {
        }
    }
    public class UnAuthorizedException : Exception
    {
        public ResponseCode _ResponseCode { get; set; }
        public UnAuthorizedException(ResponseCode responseCode)
        {
            _ResponseCode = responseCode;
        }
    }
    public class LoginIdExpireException : Exception
    {
        public LoginIdExpireException()
        {
        }
    }
}

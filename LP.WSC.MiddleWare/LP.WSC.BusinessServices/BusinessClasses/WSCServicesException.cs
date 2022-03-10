using System;
using LP.WSC.DataContracts;

namespace LP.WSC.BusinessServices.BusinessClasses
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

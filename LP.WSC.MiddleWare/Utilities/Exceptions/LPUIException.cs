using System;
using System.ServiceModel;

namespace LP.Core.Utilities.Exceptions
{
    [Serializable]
    public class LPUIException : ApplicationException
    {
        public const string GenericCode = "-1";
        private string _code;
        private string _message;


        public LPUIException(string code, string message)
        {
            _code = code;

            _message = message;
        }


        //To be used for the UI errors -- read from the resource file directly 
        public LPUIException(string code)
        {
            _code = code;
        }



        public LPUIException(Exception ex)
        {
            _code = GenericCode;

            _message = ex.Message;
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }

        public new string Message
        {
            get { return _message; }
            set { _message = value; }
        }

       
    }
}
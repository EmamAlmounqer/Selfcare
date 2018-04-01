using System;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.UpdateEmail
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    public class APIResponse
    {
        public string result { get; set; }
        public string reason { get; set; }
        public bool role { get; set; }
        public bool free { get; set; }
        public string email { get; set; }
        public bool success { get; set; }
    }

}

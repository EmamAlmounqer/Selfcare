using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Connect
{
    [Serializable]
    [DataContract]
    public class ServicesLoginData : ReturnResponse
    {
        [DataMember]
        public string LoginID { get; set; }
        public ServicesLoginData()
            : base()
        {
        }
    }
}

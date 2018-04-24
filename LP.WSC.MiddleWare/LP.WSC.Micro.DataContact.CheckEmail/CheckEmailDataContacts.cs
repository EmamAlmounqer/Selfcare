using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.CheckEmail
{
    [Serializable]
    [DataContract]
    public class CheckEmailResponse : ReturnResponse
    {
        public CheckEmailResponse()
        {
            Status = new CheckEmailStatus();
        }
        [DataMember]
        public CheckEmailStatus Status { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CheckEmailStatus
    {
        [DataMember]
        public int? Code { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string ProductId { set; get; }
    }
}

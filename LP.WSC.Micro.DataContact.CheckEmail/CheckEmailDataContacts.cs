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
    public class CheckCredentialsResponse : ReturnResponse
    {
        [DataMember]
        public Response Response { set; get; }

    }

    [Serializable]
    [DataContract]
    public class Response: ReturnResponse
    {
        [DataMember]
        public bool IsSuccess { set; get; }
    }
    [Serializable]
    [DataContract]
    public class MSISDNByIMSIResponse : ReturnResponse
    {
        [DataMember]
        public string MSISDN { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckEmailStatus
    {
        [DataMember]
        public int? Code { set; get; }
        [DataMember]
        public string Name { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckMSISDNResponse : ReturnResponse
    {
        public CheckMSISDNResponse()
        {
            Status = new CheckMSISDNStatus();
        }
        [DataMember]
        public CheckMSISDNStatus Status { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CheckMSISDNStatus
    {
        [DataMember]
        public int? Code { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string Email { set; get; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }


}

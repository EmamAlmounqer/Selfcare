using LP.WSC.Core.General;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Tygo.V1
{

    [Serializable]
    [DataContract]
    public class NafathLoginRequest
    {
        [DataMember]
        [Required(ErrorMessage = "nationality_id_number is required")]
        public string nationality_id_number { set; get; }

        [DataMember]
        [Required(ErrorMessage = "service is required")]
        public string service { set; get; }
    }

    [Serializable]
    [DataContract]
    public class NafathLoginResponse : ReturnResponse
    {
        [DataMember]
        public string transId { set; get; }

        [DataMember]
        public string random { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckNafathRandomNumberRequest
    {
        [DataMember]
        public string nafathTransactionId { set; get; }

    }

    [Serializable]
    [DataContract]
    public class CheckNafathRandomNumberResponse : ReturnResponse
    {
        [DataMember]
        public string status { set; get; }

        [DataMember]
        public string transId { set; get; }
    }

    #region Standard Response Models

    [Serializable]
    [DataContract]
    public class NafathLoginStandardResponse
    {
        [DataMember]
        public string nafathTransactionId { get; set; }

        [DataMember]
        public string random { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CheckNafathRandomNumberStandardResponse
    {
        [DataMember]
        public string status { get; set; }
    }

    #endregion

}
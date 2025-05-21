using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.MNP
{
    [Serializable]
    [DataContract]
    public class MNPResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class OperatorsInfoResponse : ReturnResponse
    {
        [DataMember]
        public List<ListOfOperators> Operators { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ListOfOperators : ReturnResponse
    {
        [DataMember]
        public int Id { set; get; }
        [DataMember]
        public string Operator { set; get; }
    }
    [Serializable]
    [DataContract]
    public class MNPStatusResponse : ReturnResponse
    {
        [DataMember]
        public int MNPStatus { set; get; }

        [DataMember]
        public string Operator { set; get; }

        [DataMember]
        public string SubmitDate { set; get; }

        [DataMember]
        public bool CanRetry { set; get; }

        [DataMember]
        public int Code { set; get; }

        [DataMember]
        public string Message { set; get; }
    }
    [Serializable]
    [DataContract]
    public class SubmitFormAndVerifyResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class RebookMNPResponse : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class CancelationRequestResponse : ReturnResponse
    {
        [DataMember]
        public int Status { set; get; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public enum eMNPStatus
    {
        [EnumMember]
        Pending = 1,
        [EnumMember]
        Rejected = 2,
        [EnumMember]
        Activated = 3,
        [EnumMember]
        Cancel = 4,
        [EnumMember]
        Accepted = 5,
        [EnumMember]
        Submitted = 6,
        [EnumMember]
        SendSMS = 7,
        [EnumMember]
        SMSReceived = 8,
        [EnumMember]
        SMSNotReceived = 9,
        [EnumMember]
        ActivationFailed = 10,
        [EnumMember]
        MNPDonePendingActivation = 11,
        [EnumMember]
        ActivationReceived = 12,
        [EnumMember]
        MNPSubmissionFailed = 13,


    }

    [Serializable]
    [DataContract]
    public enum eMNPCancelationStatus
    {
        [EnumMember]
        Success = 1,
        [EnumMember]
        InProgress = 2,
        [EnumMember]
        AlreadyCanceled = 3,
        [EnumMember]
        CanNotBeCancel = 4,


    }



    [Serializable]
    [DataContract]
    public enum eprocess
    {
        [EnumMember]
        regular = 1,
        [EnumMember]
        family = 2,


    }

    [Serializable]
    [DataContract]
    public class NumberDetailsResponse : ReturnResponse
    {
        [DataMember]
        public double Amount { set; get; }   
        [DataMember]
        public double ServiceCharge { set; get; }

        [DataMember]
        public string OperatorName { set; get; }  
        [DataMember]
        public string MobileType { set; get; }

        [DataMember]
        public string OperatorId { set; get; }
        [DataMember]
        public string MNPOTPExpiryDate { set; get; }
    }
}

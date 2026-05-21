using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContract.Activations
{

    [Serializable]
    [DataContract]
    public class ModulesResponse : ReturnResponse
    {
        [DataMember]
        public List<modules> Modules { get; set; }

    }
    [Serializable]
    [DataContract]
    public class ListOfCustomerData : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class modules : ReturnResponse
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string ProcessName { get; set; }
        [DataMember]
        public bool IsFulfilled { get; set; }
        [DataMember]
        public List<Fulfuilments> Fulfilments { get; set; }


    }
    [Serializable]
    [DataContract]
    public class Fulfuilments : ReturnResponse
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Key { get; set; }

        [DataMember]
        public bool Mandatory { get; set; }

        [DataMember]
        public bool IsFulfilled { get; set; }

        [DataMember]
        public data Data { get; set; }

        [DataMember]
        public int ModuleState { get; set; }

    }
    [Serializable]
    [DataContract]
    public class data : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public bool IsESimSelected { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string IMSI { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public decimal TotalCost { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CardNumber { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CardExpiry { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool IsPaid { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Token { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ExpiryDate { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool IsValid { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Operation { get; set; }
        [DataMember]
        public string DialogType { get; set; }
        [DataMember]
        public string DialogKey { get; set; }



    }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        [DataMember]
        public bool IsQSA { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TokenResponse : ReturnResponse
    {
        [DataMember]
        public string Token { get; set; }

        [DataMember]
        public string ExpiryDate { get; set; }



    }
    [Serializable]
    [DataContract]
    public class ManualRetryResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class SIMResponse : ReturnResponse
    {
        [DataMember]
        public bool IsESIM { get; set; }

        [DataMember]
        public string IMSI { get; set; }

        [DataMember]
        public decimal SimPrice { get; set; }

        [DataMember]
        public bool promotedEsim { get; set; }

        [DataMember]
        public string PlanName { get; set; }

        [DataMember]
        public bool IsQSA { get; set; }




    }

    [Serializable]
    [DataContract]
    public class UserCityResponse : ReturnResponse
    {
        [DataMember]
        public bool ValidateCity { get; set; }

    }
    [Serializable]
    [DataContract]
    public class SelfActivationResponse : ReturnResponse
    {
        [DataMember]
        public string SMDP_URL { get; set; }
    }

    [Serializable]
    [DataContract]
    public enum eModuleState
    {
        [EnumMember]
        Enabled = 1,
        [EnumMember]
        InProgress = 2,
        [EnumMember]
        Completed = 3,
        [EnumMember]
        Disabled = 4,
        [EnumMember]
        Expired = 5,


    }

    [Serializable]
    [DataContract]
    public enum eFulfilment
    {
        [EnumMember]
        Absher = 1,
        [EnumMember]
        Payment = 2,
        [EnumMember]
        Sim = 3,
        [EnumMember]
        ActivationDelivery = 4,
        [EnumMember]
        SIMDelivery = 5,



    }

    [Serializable]
    [DataContract]
    public enum eDelivery
    {
        [EnumMember]
        DeliveryRequested = 1,
        [EnumMember]
        DeliveryInProgress = 2,
        [EnumMember]
        SIMDelivered = 3,
        [EnumMember]
        NoDelivery = 4,
    }

    [Serializable]
    [DataContract]
    public class IsFulfilledAndData
    {
        [DataMember]
        public bool IsFulfilled { get; set; }
        [DataMember]
        public data Data { get; set; }
    }

    [Serializable]
    [DataContract]
    public enum eDeliveryRequestStatus
    {
        [EnumMember]
        Initial = 1,
        [EnumMember]
        WaitingToAssignToDelivery = 2,
        [EnumMember]
        Confirmed = 3,
        [EnumMember]
        Canceled = 4,
        [EnumMember]
        AutoCanceled = 5,
        [EnumMember]
        OldData = 6
    }

    [Serializable]
    [DataContract]
    public enum eBookingStatus
    {
        [EnumMember]
        NumberNotChanged = 0,
        [EnumMember]
        NumberChanged = 1,
        [EnumMember]
        NumberRecovery = 2
    }


    public enum ereplacementOperation
    {

        SIM,
        eSIM

    }

    [Serializable]
    [DataContract]
    public class RequestActivation : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class submitCustomerContact : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class UserIdentity : ReturnResponse
    {
        [DataMember]
        public bool IsValid { get; set; }

        [DataMember]
        public string AbsherToken { get; set; }
        public string transactionId { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SendActivationOTP : ReturnResponse
    {
    }

    [DataContract]
    public class PostEventData
    {
        public PostEventData()
        {
            EventParam = new List<EventParam>();
        }
        [DataMember]
        public List<EventParam> EventParam { get; set; }
    }

    public class EventParam
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Value { get; set; }
    }




    [Serializable]
    [DataContract]
    public class RequestAbsherResponse : ReturnResponse
    {

        [DataMember]
        public string TransactionId { get; set; }
        [DataMember]
        public string AbsherIndividualAppDeepLink { get; set; }

    }

    [Serializable]
    [DataContract]
    public class AbsherCheckStatusResponse : ReturnResponse
    {
        [DataMember]
        public string Status { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PromissoryNoteResponse : ReturnResponse
    {
        [DataMember]
        public int id { get; set; }
        [DataMember]
        public string status { get; set; }

        [DataMember]
        public string createdAt { get; set; }

        [DataMember]
        public string updatedAt { get; set; }
    }



    [Serializable]
    [DataContract]
    public class PromissoryNoteStatusResponse : ReturnResponse
    {
        [DataMember]
        public long id { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public decimal totalAmount { get; set; }
        [DataMember]
        public bool isClaimed { get; set; }
        [DataMember]
        public DateTime createdAt { get; set; }
        [DataMember]
        public DateTime updatedAt { get; set; }

    }

}
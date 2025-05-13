using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace LP.WSC.Micro.DataContract.PACI
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class CheckAndSubmitPACIResponse : ReturnResponse
    {
        [DataMember]
        public bool HasPACI { set; get; }
    }


    [Serializable]
    [DataContract]
    public class CheckExpiryDateResponse : ReturnResponse
    {
        [DataMember]
        public bool DisplayWidget { set; get; }
        [DataMember]
        public DateTime? ExpiryDate { set; get; }
        [DataMember]
        public int? RemainingDays { set; get; }
        [DataMember]
        public string IdType { set; get; }
    }

    [Serializable]
    [DataContract]
    public class StatusPACIResponse : ReturnResponse
    {
        [DataMember]
        public int Status { set; get; }
    }


    [DataContract]
    public enum PACIStatus
    {
        [EnumMember]
        NoRequestReceived = 0,
        [EnumMember]
        Pending_InProgress = 1,
        [EnumMember]
        Failed = 2,
        [EnumMember]
        Success = 3,
        [EnumMember]
        Mismatch = 4
    }

    [DataContract]
    public enum VerificationLevels
    {
        [EnumMember]
        None = 0,
        [EnumMember]
        Low = 10,
        [EnumMember]
        Medium = 20,
        [EnumMember]
        High = 30
    }

    [Serializable]
    [DataContract]
    public enum IdType
    {
        [EnumMember]
        CivilID = 1,
        [EnumMember]
        Passport = 2,
        [EnumMember]
        GCCId = 3,
        [EnumMember]
        Bedon = 4
    }


    [Serializable]
    [DataContract]
    public enum Gender
    {
        [EnumMember]
        Male = 1,
        [EnumMember]
        Female = 2,
    }

    [Serializable]
    [DataContract]
    public enum IdentityProvider
    {
        [EnumMember]
        OCR = 1,
        [EnumMember]
        PACI = 2,
    }

    public class InitiateAuthRequestPNResponseCallBack
    {
        public PACIDataObj PACIData { get; set; }
        public string dspCorrelationID { get; set; }
        public string channelID { get; set; }
        public string channelTrxID { get; set; }
        public AdditionalDataObj additionalData { get; set; }
        public ErrorObj errorObj { get; set; }
    }

    public class PACIDataObj
    {
        public MIDAuthSignResponseObj MIDAuthSignResponse { get; set; }
    }

    public class MIDAuthSignResponseObj
    {
        public RequestDetailsObj RequestDetails { get; set; }
        public ResultDetailsObj ResultDetails { get; set; }
        public PersonalDataObj PersonalData { get; set; }
        public SignatureObj Signature { get; set; }
    }

    public class RequestDetailsObj
    {
        public string RequestID { get; set; }
        public string RequestType { get; set; }
        public string ServiceProviderId { get; set; }
        public ChallengeObj Challenge { get; set; }
        public string CivilNo { get; set; }

    }

    public class ResultDetailsObj
    {
        public string ResultCode { get; set; }
        public string UserAction { get; set; }
        public string UserCivilNo { get; set; }
        public string UserCertificate { get; set; }
        public string SignatureData { get; set; }
        public string HashAlgorithm { get; set; }
        public string SigningDatatype { get; set; }
        public string TransactionDate { get; set; }
    }

    public class ChallengeObj
    {
        public string ServiceProviderID { get; set; }
        public string Challenge { get; set; }
        public string Datetime { get; set; }
        public string Prompt { get; set; }
    }

    public class PersonalDataObj
    {
        public string CivilID { get; set; }
        public string FullNameAr { get; set; }
        public string FullNameEn { get; set; }
        public string NationalityEn { get; set; }
        public string NationalityAr { get; set; }
        public string BirthDate { get; set; }
        public string Gender { get; set; }
        public string MobileNumber { get; set; }
        public string EmailAddress { get; set; }
        public string BloodGroup { get; set; }
        public string Photo { get; set; }
        public string CardExpiryDate { get; set; }
        public string DocumentNumber { get; set; }

        public string PassportNumber { get; set; }
        public GovDataObj GovData { get; set; }
        public AddressObj Address { get; set; }
    }

    public class GovDataObj
    {
        public string CivilIdExpiryDate { get; set; }
        public string MOIReference { get; set; }
        public string SponsorName { get; set; }
    }

    public class AddressObj
    {
        public string Governerate { get; set; }
        public string Area { get; set; }
        public string PaciBuildingNumber { get; set; }
        public string BuildingType { get; set; }
        public string FloorNumber { get; set; }
        public string BuildingNumber { get; set; }
        public string BlockNumber { get; set; }
        public string UnitNumber { get; set; }
        public string StreetName { get; set; }
        public string UnitType { get; set; }
    }

    public class SignatureObj
    {
        public string SignatureData { get; set; }
        public string SigningCertificate { get; set; }
    }
    public class ErrorObj
    {
        public int errorNumber { get; set; }
        public string errorMessage { get; set; }
    }

    public class AdditionalDataObj
    {
        public AdditionalData additionalData { get; set; }
    }

    public class AdditionalData
    {
        public string DateSent { get; set; }
        public CaptureMethodsObj CaptureMethods { get; set; }
    }


    public class CaptureMethodsObj
    {
        public string Method { get; set; }
        public string CardType { get; set; }
    }


    [DataContract]
    public class CustomerIdUpdateNotificaitonRequest
    {
        [DataMember] public int crmContactId { get; set; }
        [DataMember] public DealerInfo dealerInfo { get; set; }
        [DataMember] public string msisdn { get; set; }
    }

    public class DealerInfo
    {
        public string channel { get; set; }
        public string dealerCode { get; set; }
        public string language { get; set; }
        public string sessionToken { get; set; }
    }

}

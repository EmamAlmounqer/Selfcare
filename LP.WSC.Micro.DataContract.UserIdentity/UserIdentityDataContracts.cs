using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.UserIdentity
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class OCRDataResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class OCRImagesResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class SignatureResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class UploadCustomerImageResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class CheckEligiiblityStatusResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }
        [DataMember]
        public string IdType { set; get; }
        [DataMember]
        public string Nationalitydescription { set; get; }
        [DataMember]
        public string IdNumber { set; get; }
        [DataMember]
        public string Age { set; get; }
        [DataMember]
        public string ResponseCode { set; get; }
        [DataMember]
        public string ResponseMessage { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckEligibilityResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }
    }



    [Serializable]
    [DataContract]
    public class GovernoratesAreasResponse : ReturnResponse
    {
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string NameAr { set; get; }
        [DataMember]
        public List<Area> Areas { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Area : ReturnResponse
    {
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string NameAr { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubmitAddressResponse : ReturnResponse
    {

    }
    

    [Serializable]
    [DataContract]
    public enum IdentityImageType
    {
        [EnumMember]
        SignatureOnID = 1,
        [EnumMember]
        FrontPageDocument = 2,
        [EnumMember]
        BackPageDocument = 3,
        [EnumMember]
        UserSignature = 4,
        [EnumMember]
        Selfie = 5,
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
}

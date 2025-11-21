using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;
using Newtonsoft.Json;

namespace LP.WSC.Micro.DataContract.CheckEligibility
{
    [Serializable]
    [DataContract]
    public class GetTypeResponse : ReturnResponse
    {
        [DataMember]
        public List<ListOfTypes> Types { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ListOfTypes : ReturnResponse
    {
        [DataMember]
        public string Id { set; get; }
        [DataMember]
        public string Type { set; get; }
    }

    [Serializable]
    [DataContract]
    public class NationalitiesResponse : ReturnResponse
    {
        [DataMember]
        public List<ListOfNationalities> Nationalities { set; get; }

    }

    public class Country
    {
        public string Name { get; set; }
        public int Code { get; set; }
        public string IsoCode { get; set; }
    }

    public class NationalitiesAPIResponse
    {
        public List<Country> CountryList { get; set; }
        public int ResponseCode { get; set; }
        public string Message { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ListOfNationalities : ReturnResponse
    {
        [DataMember]
        public string Id { set; get; }
        [DataMember]
        public string Nationality { set; get; }
        [DataMember]
        public string isoCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CitiesResponse : ReturnResponse
    {
        [DataMember]
        public List<ListOfCities> Cities { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ListOfCities : ReturnResponse
    {
        [DataMember]
        public int Id { set; get; }
        [DataMember]
        public string City { set; get; }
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
    public class CheckEligibilityV2Response : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public bool OTPNeeded { set; get; }

        [DataMember]
        public bool IsPostPaid { set; get; }

    }

    [Serializable]
    [DataContract]
    public class IsEligibleForAbsherResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }


    }

    [Serializable]
    [DataContract]
    public class PhysicalSimDeliveryOptionsResponse : ReturnResponse
    {
        [DataMember(Name = "needs_delivery")]
        public bool NeedsDelivery { get; set; }
        [DataMember(Name = "visit_store")]
        public bool VisitStore { get; set; }
    }

    [Serializable]
    [DataContract]
    public class IsEligibleForPostpaidResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public bool CRMINFOMissing { set; get; }


        [DataMember]
        public CRMINFO CRMINFO { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CRMINFO
    {
        [DataMember]
        public string FirstName { set; get; }
        [DataMember]
        public string LastName { set; get; }
        [DataMember]
        public string DateOfBirth { set; get; }
        [DataMember]
        public int? MaritalStatus { set; get; }
        [DataMember]
        public int? Gender { set; get; }
        [DataMember]
        public string Residence { set; get; }
        [DataMember]
        public string Nationality { set; get; }
        [DataMember]
        public string PhoneNumber { set; get; }
    }




    [Serializable]
    [DataContract]
    public class TahaqoqRequest
    {
        [DataMember]
        public string mobileNumber { set; get; }
        [DataMember]
        public string personId { set; get; }
        [DataMember]
        public string personIdType { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum IdType
    {
        [EnumMember]
        Passport = 1,
        [EnumMember]
        CivilID = 2,
        [EnumMember]
        GCCId = 3
    }

    [Serializable]
    [DataContract]
    public class MaritalStatusesAndGendersResponse : ReturnResponse
    {
        [DataMember]
        public List<Lookup> MaritalStatuses { set; get; }
        [DataMember]
        public List<Lookup> Genders { set; get; }


    }
    [Serializable]
    [DataContract]
    public class Lookup
    {
        [DataMember]
        public int Id { set; get; }
        [DataMember]
        public string NameEn { set; get; }
        [DataMember]
        public string NameAR { set; get; }
        [DataMember]
        public string Code { set; get; }


    }
    [Serializable]
    [DataContract]
    public class SIMDeloveryOptionsResponse : ReturnResponse
    {
        [DataMember]
        public bool esim { set; get; }
        [DataMember]
        public bool needs_delivery { set; get; }

        [DataMember]
        public bool visit_store { set; get; }
        [DataMember]
        public bool already_have_sim { set; get; }

    }
}

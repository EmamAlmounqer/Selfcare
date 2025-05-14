using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.FamilyCheckEligibility
{
    public class EvaluateCustomerResponse
    {
        public bool AllowPostpaidActivation { get; set; }
        public bool AllowPreToPostMigration { get; set; }
        public bool AllowPPLUpgrade { get; set; }
        public bool IsDepositRequired { get; set; }
        public decimal DepositAmount { get; set; }
        public bool IsAdvancePaymentRequired { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string RankScoreSource { get; set; }
        public bool IsEligible { get; set; }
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

    [Serializable]
    [DataContract]
    public class ListOfNationalities : ReturnResponse
    {
        [DataMember]
        public string Id { set; get; }
        [DataMember]
        public string Nationality { set; get; }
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
    public class FamilyCheckEligibilityResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public string IDType { set; get; }

        [DataMember]
        public string CityId { set; get; }

        [DataMember]
        public string CityDescription { set; get; }

        [DataMember]
        public string NationalityId { set; get; }

        [DataMember]
        public string NationalityDescription { set; get; }

        [DataMember]
        public string IDNumber { set; get; }

       


    }

    [Serializable]
    [DataContract]
    public class FamilyCheckEligibilityV2Response : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public string IDType { set; get; }

        [DataMember]
        public string CityId { set; get; }

        [DataMember]
        public string CityDescription { set; get; }

        [DataMember]
        public string NationalityId { set; get; }

        [DataMember]
        public string NationalityDescription { set; get; }

        [DataMember]
        public string IDNumber { set; get; }

        [DataMember]
        public bool IsContactNumberEligible { set; get; }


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


}

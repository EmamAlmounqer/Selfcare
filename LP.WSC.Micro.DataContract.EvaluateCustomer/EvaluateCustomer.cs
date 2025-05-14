using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.EvaluateCustomer
{
    [Serializable]
    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public int Code { get; set; }
        [DataMember]
        public string ErrorMessage { get; set; }

        public ResponseResult()
        {

            IsSuccess = true;
            Code = 1;
            ErrorMessage = string.Empty;
        }


    }

    [Serializable]
    [DataContract]
    public class ScoringResponse
    {
        [DataMember] 
        public Scoring Scoring { get; set; }

        [DataMember]
        public ResponseResult responseResult { get; set; }
        public ScoringResponse()
        {
            responseResult=new ResponseResult();
        }
    }
    [Serializable]
    [DataContract]
    public class Scoring
    {
        [DataMember]
        public int score { get; set; }
        [DataMember]
        public int SimaScore { get; set; }
        [DataMember]
        public string source { get; set; }
    }
    public class LoginResponse
    {
        public bool isSuccess { get; set; }
        public LoginResponseData data { get; set; }
        public string message { get; set; }
    }

    public class LoginResponseData
    {
        public string token { get; set; }
    }
    public class IdentityInfo
    {
        public int idType { get; set; }
        public string idNumber { get; set; }
    }

    public class ApplicationDetails
    {
        public double? amount { get; set; }
        public int productType { get; set; }
    }

    public class DemographicInfo
    {
        public bool isHijriIDExpiryDate { get; set; }
        public string idExpiryDate { get; set; }
        public int nationality { get; set; }
        public int maritalStatus { get; set; }
        public bool isHijriDateOfBirth { get; set; }
        public string dateOfBirth { get; set; }
        public string firstName { get; set; }
        public int gender { get; set; }
        public string secondName { get; set; }
        public string thirdName { get; set; }
        public string familyName { get; set; }
    }

    public class ScoreRequest
    {
        public IdentityInfo identityInfo { get; set; }
        public ApplicationDetails applicationDetails { get; set; }
        public DemographicInfo demographicInfo { get; set; }
        public bool accept { get; set; }
        public string referenceNumber { get; set; }
    }
    
    public class ErrorResponse
    {
        public string title { get; set; }
        public int status { get; set; }
        public string detail { get; set; }
        public string instance { get; set; }
        public dynamic errors { get; set; }
    }
    public class BadRequest
    {
        public bool isSuccess { get; set; }
        public string data { get; set; }
        public string message { get; set; }
    }
    //public class Country
    //{
    //    public int Couid { get; set; }
    //    public string CouNameEN { get; set; }
    //    public string CouNameAR { get; set; }
    //    public string CouCode { get; set; }
    //    public int DialCode { get; set; }
    //}

    //public class CountryData
    //{
    //    public List<Country> Countries { get; set; }
    //}

    //public class CountryApiResponse
    //{
    //    public string Message { get; set; }
    //    public bool IsSuccess { get; set; }
    //    public CountryData Data { get; set; }
    //}
    public class ApiResponse
    {
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public Data Data { get; set; }
    }

    public class Data
    {
        public string ReportStatus { get; set; }
        public string ReportDate { get; set; }
        public ReportDetails ReportDetails { get; set; }
        public ProvidedDemographicsInfo ProvidedDemographicsInfo { get; set; }
        public AvailableDemographicsInfo AvailableDemographicsInfo { get; set; }
        public List<Score> Score { get; set; }
        public List<PrevEnquiry> PrevEnquiries { get; set; }
        public SummaryInfo SummaryInfo { get; set; }
        public DisclaimerText DisclerText { get; set; }
    }

    public class ReportDetails
    {
        public string ReportDate { get; set; }
        public string EnquiryType { get; set; }
        public string ProductType { get; set; }
        public string EnquiryNumber { get; set; }
        public string NumberOfApplicants { get; set; }
        public string AccountType { get; set; }
        public string ReferenceNumber { get; set; }
        public string Amount { get; set; }
        public MemberType MemberType { get; set; }
        public Status Status { get; set; }
    }

    public class MemberType
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string NameAr { get; set; }
        public string Name { get; set; }
    }

    public class Status
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string NameAr { get; set; }
        public string Name { get; set; }
    }

    public class ProvidedDemographicsInfo
    {
        public string DemIDNumber { get; set; }
        public DemIDType DemIDType { get; set; }
        public string DemIDExpiryDate { get; set; }
        public DemApplicantType DemApplicantType { get; set; }
        public string DemCustomerName { get; set; }
        public string DemFamilyName { get; set; }
        public string DemFirstName { get; set; }
        public string DemSecondName { get; set; }
        public string DemThirdName { get; set; }
        public string DemCustomerNameAr { get; set; }
        public string DemFamilyNameAr { get; set; }
        public string DemFirstNameAr { get; set; }
        public string DemSecondNameAr { get; set; }
        public string DemThirdNameAr { get; set; }
        public string DemDateOfBirth { get; set; }
        public string DemGender { get; set; }
        public DemMaritalStatus DemMaritalStatus { get; set; }
        public DemNationality DemNationality { get; set; }
    }

    public class AvailableDemographicsInfo
    {
        public string DemIDNumber { get; set; }
        public DemIDType DemIDType { get; set; }
        public string DemIDExpiryDate { get; set; }
        public DemApplicantType DemApplicantType { get; set; }
        public string DemCustomerName { get; set; }
        public string DemFamilyName { get; set; }
        public string DemFirstName { get; set; }
        public string DemSecondName { get; set; }
        public string DemThirdName { get; set; }
        public string DemCustomerNameAr { get; set; }
        public string DemFamilyNameAr { get; set; }
        public string DemFirstNameAr { get; set; }
        public string DemSecondNameAr { get; set; }
        public string DemThirdNameAr { get; set; }
        public string DemDateOfBirth { get; set; }
        public string DemGender { get; set; }
        public DemMaritalStatus DemMaritalStatus { get; set; }
        public DemNationality DemNationality { get; set; }
    }

    public class DemIDType
    {
        public int TypeID { get; set; }
        public string TypeNameEN { get; set; }
        public string TypeNameAR { get; set; }
        public string IdTypeCode { get; set; }
    }

    public class DemApplicantType
    {
        public int ApplicantTypeID { get; set; }
        public string ApplicantTypeCode { get; set; }
        public string ApplicantTypeNameEN { get; set; }
        public string ApplicantTypeNameAR { get; set; }
    }

    public class DemMaritalStatus
    {
        public int MatrialStatusId { get; set; }
        public string StatusNameEN { get; set; }
        public string StatusNameAR { get; set; }
        public string MaritalStatusCode { get; set; }
    }

    public class DemNationality
    {
        public int Couid { get; set; }
        public string CouNameEN { get; set; }
        public string CouNameAR { get; set; }
        public string CouCode { get; set; }
    }

    public class Score
    {
        public int score { get; set; }
        public List<ReasonCode> ReasonCodes { get; set; }
        public ScoreCard ScoreCard { get; set; }
        public int MinimumScore { get; set; }
        public int MaximumScore { get; set; }
        public int ScoreIndex { get; set; }
        public string Error { get; set; }
    }

    public class ReasonCode
    {
        public string ScoreReasonCodeName { get; set; }
        public string ScoreReasonCodeDescAr { get; set; }
        public string ScoreReasonCodeDescEn { get; set; }
    }

    public class ScoreCard
    {
        public string ScoreCardCode { get; set; }
        public string ScoreCardDescAr { get; set; }
        public string ScoreCardDescEn { get; set; }
    }

    public class PrevEnquiry
    {
        public string PrevEnqDate { get; set; }
        public PreEnqType PreEnqType { get; set; }
        public PrevEnqEnquirer PrevEnqEnquirer { get; set; }
        public string PrevEnqMemberRef { get; set; }
        public string PrevEnquirerName { get; set; }
        public string PrevEnquirerNameAr { get; set; }
        public PrevEnqProductTypeDesc PrevEnqProductTypeDesc { get; set; }
        public decimal PrevEnqAmount { get; set; }
        public OtherReason OtherReason { get; set; }
    }

    public class PreEnqType
    {
        public string EnqTypeCode { get; set; }
        public string EnqTypeDescriptionAr { get; set; }
        public string EnqTypeDescriptionEn { get; set; }
    }

    public class PrevEnqEnquirer
    {
        public string MemberCode { get; set; }
        public string MemberNameEN { get; set; }
        public string MemberNameAR { get; set; }
    }

    public class PrevEnqProductTypeDesc
    {
        public int ProductId { get; set; }
        public string Code { get; set; }
        public string TextEn { get; set; }
        public string TextAr { get; set; }
    }

    public class OtherReason
    {
        public string EnquiryReasonCodeDescEn { get; set; }
        public string EnquiryReasonCodeDescAr { get; set; }
        public string EnquiryReasonCodeName { get; set; }
    }

    public class SummaryInfo
    {
        public int SummActiveCreditInstruments { get; set; }
        public int SummDefaults { get; set; }
        public string SummEarliestIssueDate { get; set; }
        public decimal SummTotalLimits { get; set; }
        public decimal SummTotalGuaranteedLimits { get; set; }
        public decimal SummTotalLiabilities { get; set; }
        public decimal SummTotalGuaranteedLiabilities { get; set; }
        public int SummTotalDefaults { get; set; }
        public decimal SummCurrentDelinquentBalance { get; set; }
        public int SummPreviousEnquiries { get; set; }
        public int SummPreviousEnquiriesThisMonth { get; set; }
        public int SummGuaranteedCreditInstruments { get; set; }
    }

    public class DisclaimerText
    {
        public string DiscTextDescAr { get; set; }
        public string DiscTextDescEn { get; set; }
    }
}

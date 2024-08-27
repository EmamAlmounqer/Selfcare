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

            IsSuccess = false;
            Code = 0;
            ErrorMessage = string.Empty;
        }


    }

    [Serializable]
        [DataContract]
        public class ScoringResponse
    {
        [DataMember]
        public int score { get; set; }
        [DataMember]
        public int SimaScore { get; set; }
        [DataMember]
        public string source { get; set; }
        [DataMember]
        public ResponseResult responseResult { get; set; }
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
    public class ScoreView
    {
        public string score { get; set; }
        public int minimumScore { get; set; }
        public int maximumScore { get; set; }
        public int scoreIndex { get; set; }
        public string error { get; set; }
        public string scoreMessage { get; set; }
    }

    public class Data
    {
        public List<ScoreView> scoreView { get; set; }
        public string referenceNumber { get; set; }
    }

    public class SuccessSemaScoreResponse
    {
        public string message { get; set; }
        public bool isSuccess { get; set; }
        public Data data { get; set; }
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
}

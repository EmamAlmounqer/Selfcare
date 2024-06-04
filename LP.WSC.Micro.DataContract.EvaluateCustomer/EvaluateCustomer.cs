using System;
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
        public string source { get; set; }
        [DataMember]
        public ResponseResult responseResult { get; set; }
    }
}

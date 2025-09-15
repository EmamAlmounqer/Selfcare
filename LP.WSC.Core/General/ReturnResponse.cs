using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LP.WSC.Core.General
{
    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public string SuccessMessage { get; set; }
        [DataMember]
        public int Code { get; set; }
        [DataMember]
        public string ErrorMessage { get; set; }

        public ResponseResult()
        {

            IsSuccess = false;
            SuccessMessage = string.Empty;
            Code = 0;
            ErrorMessage = string.Empty;
        }


    }

    [Serializable]
    [DataContract]
    public class GenerateEmailByMSISDNResponse: ReturnResponse
    {
        [DataMember]
        public string Email { get; set; }
       

    }



    [Serializable]
    [DataContract]
    public abstract class ReturnedResult<T>
    {
        [DataMember]
        public ResponseResult response { get; set; }
        [DataMember]
        public List<T> ListResult { get; set; }
    }
    [Serializable]
    [DataContract]
    public abstract class ReturnResponse
    {
#if BuiltForWCF

       [DataMember]
        public ResponseResult Response { get; set; }

        public ReturnResponse()
        {
            Response = new ResponseResult();
        }
#else
        [DataMember]
        public ResponseResult Response { get; set; }

        public ReturnResponse()
        {
            Response = new ResponseResult();
        }
#endif

    }

    [Serializable]
    [DataContract]
    public abstract class ReturnPageResponse : ReturnResponse
    {
        [DataMember]
        public int NumberCount { get; set; }
    }

    #region DeepLinking
    [Serializable]
    [DataContract]
    public class DeepLinkingRequset
    {
        [DataMember]
        public string branch_key { get; set; }
        [DataMember]
        public string campaign { get; set; }
        [DataMember]
        public string feature { get; set; }
        [DataMember]
        public string channel { get; set; }
        [DataMember]
        public List<string> tags { get; set; }
        [DataMember]
        public Data data { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Data
    {
        [DataMember]
        public string type { get; set; }
        [DataMember]
        public string screen_name { get; set; }
        [DataMember]
        public List<@params> @params { get; set; }

    }
    [Serializable]
    [DataContract]
    public class @params
    {
        [DataMember]
        public string key { set; get; }
        [DataMember]
        public string value { set; get; }
    }
    [Serializable]
    [DataContract]
    public class Response
    {
        public static object loginStatus;

        [DataMember]
        public string url { get; set; }
    }

    [Serializable]
    [DataContract]
    public class WebAPIResponse
    {
        [DataMember]
        public string ErrorMessage { get; set; }
        [DataMember]
        public int ErrorCode { get; set; }
    }
    #endregion DeepLinking
}
